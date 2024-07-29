using CSPS.Data.DBO;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using System;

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
                userInfo.UpdateTime = timestamp;
                userInfo.InsertTime = timestamp;

                provider.Insert("hive_users", userInfo);
            }
            else
            {
                // update timestamps on existing hive user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                provider.ExecuteQueryNoResult($"UPDATE hive_users SET update_time = {provider.Parameter}, hub_picture = {provider.Parameter}, app_version = {provider.Parameter}, patch_version = {provider.Parameter} where player_id = {provider.Parameter}",
                timestamp, userInfo.HubPicture, userInfo.AppVersion, userInfo.PatchVersion, userInfo.PlayerID);
            }
        }

        public static void CreateOrUpdateGameUser(HiveUserInfo hiveInfo, AbstractDataProvider provider)
        {
            var gameUserInfo = provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE hive_id = {provider.Parameter}", hiveInfo.PlayerID);

            if (gameUserInfo.Count == 0)
            {
                // create new game user
                var gameUserID = CreateGameUser(hiveInfo, provider);
                var representativeID = CharacterManager.CreateCharacterForPlayer(gameUserID, 158043, 15810, provider);
                CharacterManager.CreateCharacterForPlayer(gameUserID, 159044, 15910, provider);
                UpdateRepresentativeID(gameUserID, representativeID, provider);
            }
            else
            {
                // update timestamps on existing game user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                provider.ExecuteQueryNoResult($"UPDATE game_users SET last_login_time = {provider.Parameter} where hive_id = {provider.Parameter}",
                timestamp, hiveInfo.PlayerID);
            }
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
            if (user.Count != 1) throw new Exception($"Could not identify hive user with ID {hiveUserID}, {user.Count} matching records found");
            return user[0];
        }
    }
}