using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Shared;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class UserManager
    {
        public static void CreateOrUpdateHiveUser(HiveUserInfo userInfo, AbstractDataProvider provider)
        {
            var hiveUserCount = provider.ExecuteQuery<HiveUserInfo>($"SELECT * FROM hive_users WHERE player_id = {provider.Parameter}", userInfo.PlayerID);

            if (hiveUserCount.Count == 0)
            {
                // create new hive user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var newUserInfo = new HiveUserInfo(userInfo);
                userInfo.UpdateTime = timestamp;
                userInfo.InsertTime = timestamp;

                provider.Insert("hive_users", newUserInfo);
            }
            else
            {
                // update timestamps on existing hive user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                provider.ExecuteQueryNoResult($"UPDATE hive_users SET update_time = {provider.Parameter}, hub_picture = {provider.Parameter}, app_version = {provider.Parameter}, patch_version = {provider.Parameter} where player_id = {provider.Parameter}",
                timestamp, userInfo.HubPicture, userInfo.AppVersion, userInfo.PatchVersion, userInfo.PlayerID);
            }
        }

        // returns true if a new user was created.
        public static bool CreateOrUpdateGameUser(HiveUserInfo hiveInfo, AbstractDataProvider provider)
        {
            var gameUserInfo = provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE hive_id = {provider.Parameter}", hiveInfo.PlayerID);

            if (gameUserInfo.Count == 0)
            {
                // create new game user
                var gameUserID = CreateGameUser(hiveInfo, provider);

                // create base characters
                var representativeID = CharacterManager.CreateCharacter(gameUserID, 158043, provider);
                CharacterManager.CreateCharacter(gameUserID, 159044, provider);
                UpdateRepresentativeID(gameUserID, representativeID, provider);

                // create nexus information
                var nexusUID = NexusManager.CreateNexus(gameUserID, NexusManager.DEFAULT_NEXUS_ID, provider);
                // create the 25 base Nexus buffs for the player
                for (var index = 0; index < 25; index++)
                {
                    NexusManager.CreateNexusBuff(nexusUID, 20511 + index, provider);
                }

                // create the 23 base Object buffs for the player
                for (var index = 0; index < 23; index++)
                {
                    BattleManager.CreateObjectBuff(gameUserID, 20602 + index, provider);
                }

                // create base Items for the player
                var basicItemList = new int[] { 102, 103, 104, 1000, 2000, 2100, 2200, 2300, 2400, 2500, 3000, 5002, 5003, 5004, 5005, 5006, 5007, 5008, 5009, 5010, 5011, 5012, 5013, 6001, 6002, 6003 };
                foreach(var item in basicItemList)
                {
                    ItemManager.CreateItem(gameUserID, item, provider);
                }

                // create base summon points for the player
                ItemManager.CreateSummonPoints(gameUserID, provider);
                // create base goods for the player
                ItemManager.CreateGoods(gameUserID, provider);

                return true;
            }
            else
            {
                // update timestamps on existing game user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                provider.ExecuteQueryNoResult($"UPDATE game_users SET last_login_time = {provider.Parameter} where hive_id = {provider.Parameter}",
                timestamp, hiveInfo.PlayerID);
            }

            return false;
        }

        public static void UpdateRepresentativeID(int userID, int representativeID, AbstractDataProvider provider)
        {
            var characterInfo = CharacterManager.GetCharacterByID(representativeID, provider);
            provider.ExecuteQueryNoResult($"UPDATE game_users SET representative = {provider.Parameter}, representative_id = {provider.Parameter}, representative_costume_id = {provider.Parameter} WHERE user_id = {provider.Parameter}",
                representativeID, characterInfo.ID, 0, userID);
        }

        public static int CreateGameUser(HiveUserInfo hiveInfo, AbstractDataProvider provider)
        {
            // create new game user
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var gameUser = new GameUserInfo
            {
                HiveID = hiveInfo.PlayerID, Nickname = "", Exp = 0, Level = 1, ActingCnt = 0, WorldBossMaxPoint = 0, CharSlotCnt = 100, EquipmentSlotCnt = 600,
                RelicSlotCnt = 200, CostumeSlotCnt = 200, Representative = 1, RepresentativeId = 158043, RepresentativeCostumeId = 0, LastLoginTime = timestamp
            };
            provider.Insert("game_users", gameUser, new[] { "user_id" });

            gameUser = GetGameUserByHiveID(hiveInfo.PlayerID, provider);
            return gameUser.UserID;
        }

        public static HiveUserInfo GetHiveUser(int hiveUserID, AbstractDataProvider provider)
        {
            var user = provider.ExecuteQuery<HiveUserInfo>($"SELECT * FROM hive_users WHERE player_id = {provider.Parameter}", hiveUserID);
            if (user.Count != 1) throw new Exception($"Could not identify hive user with ID {hiveUserID}, {user.Count} matching records found");
            return user[0];
        }

        public static GameUserInfo GetGameUserByHiveID(int hiveUserID, AbstractDataProvider provider)
        {
            var user = provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE hive_id = {provider.Parameter}", hiveUserID);
            if (user.Count != 1) throw new Exception($"Could not identify game user with hive ID {hiveUserID}, {user.Count} matching records found");
            return user[0];
        }

        public static SummonPointsInfo GetSummonPointsByUserID(int userID, AbstractDataProvider provider)
        {
            var points = provider.ExecuteQuery<SummonPointsInfo>($"SELECT * FROM summon_points WHERE user_id = {provider.Parameter}", userID);
            if (points.Count != 1) throw new Exception($"Could not retrieve summon points for user {userID}");
            return points[0];
        }

        public static bool IsNickNameInUse(string nickname, AbstractDataProvider provider)
        {
            var count = provider.ExecuteQuery<int>($"SELECT nickname FROM game_users WHERE nickname = {provider.Parameter}", nickname);
            return count.Count > 0;
        }

        public static void SetUserNickName(int userID, string nickname, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE game_users SET nickname = {provider.Parameter} where user_id = {provider.Parameter}", nickname, userID);
        }

        public static RewardItem.Object GrantReward(int userID, RewardData reward, AbstractDataProvider provider)
        {
            var itemType = reward.type;
            var itemId = reward.output;
            var count = reward.value;

            switch(itemType)
            {
                case ItemConstants.GOODS_CHAR:
                    CharacterManager.CreateCharacter(userID, itemId, provider);
                    break;
                case ItemConstants.GOODS_EQUIPMENT:
                    EquipmentManager.CreateEquipment(userID, itemId, provider);
                    break;
                case ItemConstants.GOODS_ITEM:
                    ItemManager.UpdateItem(userID, itemId, count, provider);
                    break;
                default:
                    ItemManager.UpdateGoods(userID, itemId, count, provider);
                    break;
            }

            return new()
            {
                Count = reward.value,
                ItemId = reward.output
            };
        }
    }
}