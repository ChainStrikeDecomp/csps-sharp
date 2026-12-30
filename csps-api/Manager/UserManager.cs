using CSPS.Data;
using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Shared;
using GenHTTP.Api.Protocol;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace CSPS.Manager
{
    public class UserManager
    {
        public static async Task CreateOrUpdateHiveUser(HiveUserInfo userInfo, AbstractDataProvider provider)
        {
            var hiveUserCount = await provider.ExecuteQuery<HiveUserInfo>($"SELECT * FROM hive_users WHERE player_id = {provider.Parameter}", userInfo.PlayerID);

            if (hiveUserCount.Count == 0)
            {
                // create new hive user
                var timestamp = CSPSUtil.GetTimestamp();
                var newUserInfo = new HiveUserInfo(userInfo);
                userInfo.UpdateTime = timestamp;
                userInfo.InsertTime = timestamp;

                await provider.Insert("hive_users", newUserInfo);
            }
            else
            {
                // update timestamps on existing hive user
                var timestamp = CSPSUtil.GetTimestamp();
                await provider.ExecuteQueryNoResult($"UPDATE hive_users SET update_time = {provider.Parameter}, hub_picture = {provider.Parameter}, app_version = {provider.Parameter}, patch_version = {provider.Parameter} where player_id = {provider.Parameter}",
                timestamp, userInfo.HubPicture, userInfo.AppVersion, userInfo.PatchVersion, userInfo.PlayerID);
            }
        }

        public static async Task<HiveUserInfo?> CreateOrUpdateHiveProviderUser(string providerID, AbstractDataProvider provider)
        {
            if (await GetHiveUserByProviderID(providerID, provider) == null)
            {
                // create new hive user
                var timestamp = CSPSUtil.GetTimestamp();
                var newUserInfo = new HiveUserInfo()
                {
                    Channel = "hive",
                    ChannelID = "0",
                    ChannelDID = 0,
                    HubPicture = "",
                    Country = "US",
                    NetworkType = 1,
                    DeviceModel = "",
                    OsVersion = "",
                    GameIndex = "2829",
                    AppVersion = "0",
                    PatchVersion = "0",
                    ServerVersion = "0",
                    DeviceLanguage = "English",
                    GameLanguage = "en",
                    IsEmulator = 0,
                    IsRepackaged = 0,
                    Funnels = "",
                    ProviderID = providerID,
                    UpdateTime = timestamp,
                    InsertTime = timestamp
                };

                await provider.Insert("hive_users", newUserInfo, new[] { "player_id" });
            }
            else
            {
                // update timestamps on existing hive user
                var timestamp = CSPSUtil.GetTimestamp();
                await provider.ExecuteQueryNoResult($"UPDATE hive_users SET update_time = {provider.Parameter} where provider_id = {provider.Parameter}",
                timestamp, providerID);
            }

            return await GetHiveUserByProviderID(providerID, provider);
        }

        // returns true if a new user was created.
        public static async Task<bool> CreateOrUpdateGameUser(HiveUserInfo hiveInfo, AbstractDataProvider provider)
        {
            var gameUserInfo = await provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE hive_id = {provider.Parameter}", hiveInfo.PlayerID);

            if (gameUserInfo.Count == 0)
            {
                // create new game user
                var gameUserID = await CreateGameUser(hiveInfo, provider);

                // create base characters
                var representativeID = await CharacterManager.CreateCharacter(gameUserID, 158043, provider);
                var secondCharID = await CharacterManager.CreateCharacter(gameUserID, 159044, provider);
                await UpdateRepresentativeID(gameUserID, representativeID, provider);
                await CharacterManager.SetLobbyCharNum(gameUserID, representativeID, 1, provider);
                await CharacterManager.SetLobbyCharNum(gameUserID, secondCharID, 2, provider);

                // create nexus information
                var nexusUID = await NexusManager.CreateNexus(gameUserID, NexusManager.DEFAULT_NEXUS_ID, provider);
                // create the 25 base Nexus buffs for the player
                for (var index = 0; index < 25; index++)
                {
                    await NexusManager.CreateNexusBuff(nexusUID, 20510 + index, provider);
                }

                // create the 23 base Object buffs for the player
                for (var index = 0; index < 23; index++)
                {
                    await BattleManager.CreateObjectBuff(gameUserID, 20602 + index, provider);
                }

                // create base Items for the player
                var basicItemList = new int[] { 102, 103, 104, 1000, 2000, 2100, 2200, 2300, 2400, 2500, 3000, 5002, 5003, 5004, 5005, 5006, 5007, 5008, 5009, 5010, 5011, 5012, 5013, 6001, 6002, 6003 };
                foreach(var item in basicItemList)
                {
                    await ItemManager.CreateItem(gameUserID, item, provider);
                }

                // create base summon points for the player
                await ItemManager.CreateSummonPoints(gameUserID, provider);
                // create base goods for the player
                await ItemManager.CreateGoods(gameUserID, provider);

                // create guardian mission info.
                var timestamp = CSPSUtil.GetTimestamp(CSPSUtil.GetMidnight().AddDays(7));
                await MissionManager.CreateGuardianMission(gameUserID, 1019, 1, 0, timestamp, provider);

                // create stage 1 quest details, subsequent stages unlock naturally
                await QuestManager.AddQuestProgress(gameUserID, new QuestData() { id = 11010, type = 1, conditionValue = 0 }, 0, provider);

                // create magic shop details
                await CreateMagicShopData(gameUserID, provider);

                return true;
            }
            else
            {
                // update timestamps on existing game user
                var timestamp = CSPSUtil.GetTimestamp();
                await provider.ExecuteQueryNoResult($"UPDATE game_users SET last_login_time = {provider.Parameter} where hive_id = {provider.Parameter}",
                timestamp, hiveInfo.PlayerID);
            }

            return false;
        }

        public static async Task UpdateRepresentativeID(long userID, int representativeID, AbstractDataProvider provider)
        {
            var characterInfo = await CharacterManager.GetCharacterByID(representativeID, provider);
            if (characterInfo == null) return;
            await provider.ExecuteQueryNoResult($"UPDATE game_users SET representative = {provider.Parameter}, representative_id = {provider.Parameter}, representative_costume_id = {provider.Parameter} WHERE user_id = {provider.Parameter}",
                representativeID, characterInfo.ID, 0, userID);
        }

        public static async Task<long> CreateGameUser(HiveUserInfo hiveInfo, AbstractDataProvider provider)
        {
            // create new game user
            var timestamp = CSPSUtil.GetTimestamp();
            var gameUser = new GameUserInfo
            {
                HiveID = hiveInfo.PlayerID, Nickname = "", Exp = 0, Level = 1, ActingCnt = 0, WorldBossMaxPoint = 0, CharSlotCnt = 100, EquipmentSlotCnt = 600,
                RelicSlotCnt = 200, CostumeSlotCnt = 200, Representative = 1, RepresentativeId = 158043, RepresentativeCostumeId = 0, LastLoginTime = timestamp, AwakenDungeonOpen = false
            };
            await provider.Insert("game_users", gameUser, new[] { "user_id" });

            gameUser = await GetGameUserByHiveID(hiveInfo.PlayerID, provider);
            return gameUser.UserID;
        }

        public static async Task<HiveUserInfo> GetHiveUser(long hiveUserID, AbstractDataProvider provider)
        {
            var user = await provider.ExecuteQuery<HiveUserInfo>($"SELECT * FROM hive_users WHERE player_id = {provider.Parameter}", hiveUserID);
            if (user.Count != 1) throw new Exception($"Could not identify hive user with ID {hiveUserID}, {user.Count} matching records found");
            return user[0];
        }

        public static async Task<HiveUserInfo?> GetHiveUserByProviderID(string providerID, AbstractDataProvider provider)
        {
            var user = await provider.ExecuteQuery<HiveUserInfo>($"SELECT * FROM hive_users WHERE provider_id = {provider.Parameter}", providerID);
            if (user.Count != 1) return null;
            return user[0];
        }

        public static async Task SetHiveUserProviderID(long hiveUserID, string providerID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE hive_users SET provider_id = {provider.Parameter} WHERE player_id = {provider.Parameter}", providerID, hiveUserID);
        }

        public static async Task<GameUserInfo> GetGameUserByHiveID(long hiveUserID, AbstractDataProvider provider)
        {
            var user = await provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE hive_id = {provider.Parameter}", hiveUserID);
            if (user.Count != 1) throw new Exception($"Could not identify game user with hive ID {hiveUserID}, {user.Count} matching records found");
            return user[0];
        }

        public static async Task<GameUserInfo> GetGameUserByUserID(long userID, AbstractDataProvider provider)
        {
            var user = await provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE user_id = {provider.Parameter}", userID);
            if (user.Count != 1) throw new Exception($"Could not identify game user with user ID {userID}, {user.Count} matching records found");
            return user[0];
        }

        public static async Task<GameUserInfo?> GetGameUserByNickname(string nickname, AbstractDataProvider provider)
        {
            var user = await provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE nickname = {provider.Parameter}", nickname);
            if (user.Count != 1) return null;
            return user[0];
        }

        public static async Task<SummonDataInfo> GetSummonPointsByUserID(long userID, AbstractDataProvider provider)
        {
            var points = await provider.ExecuteQuery<SummonDataInfo>($"SELECT * FROM summon_data WHERE user_id = {provider.Parameter}", userID);
            if (points.Count != 1) throw new Exception($"Could not retrieve summon points for user {userID}");
            return points[0];
        }

        public static async Task<bool> IsNickNameInUse(string nickname, AbstractDataProvider provider)
        {
            var count = await provider.ExecuteQuery<int>($"SELECT nickname FROM game_users WHERE nickname = {provider.Parameter}", nickname);
            return count.Count > 0;
        }

        public static async Task SetUserNickName(long userID, string nickname, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE game_users SET nickname = {provider.Parameter} where user_id = {provider.Parameter}", nickname, userID);
        }

        public static async Task<List<object>?> GrantShopEquipment(long userID, EquipmentInfo equipment, AbstractDataProvider provider)
        {
            var playerData = await GetGameUserByUserID(userID, provider);

            var equipmentCount = (await EquipmentManager.GetEquipmentByUserID(userID, provider)).Count;
            if (equipmentCount + 1 > playerData.EquipmentSlotCnt)
            {
                return null;
            }

            await QuestManager.AddQuestProgressWithType(userID, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_ACQUIRE_EQUIPMENT
            );

            var equipmentId = await EquipmentManager.CreateEquipment(userID, equipment, provider);
            var equipmentData = await EquipmentManager.GetEquipmentByID(equipmentId, provider);
            equipmentData.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipmentData.UID, provider));
            return new()
            {
                equipmentData
            };
        }

        // this is a legacy function which doesn't handle package rewards well. try to use GrantRewardPackageAware when possible.
        public static async Task<List<object>?> GrantReward(long userID, RewardData reward, AbstractDataProvider provider)
        {
            var (result, _, _) = await GrantRewardPackageAware(userID, reward, provider);
            return result;
        }

        public static async Task<(List<object>?, int, int)> GrantRewardPackageAware(long userID, RewardData reward, AbstractDataProvider provider)
        {
            var playerData = await GetGameUserByUserID(userID, provider);

            var itemType = reward.type;
            var itemId = reward.output;
            var count = reward.value;

            var resultID = itemId;
            var resultType = itemType;

            var result = new List<object>();

            switch(itemType)
            {
                case ItemConstants.GOODS_CHAR:
                    var characterCount = (await CharacterManager.GetCharacters(userID, provider)).Count;
                    if (characterCount + count > playerData.CharSlotCnt)
                    {
                        return (null, 0, 0);
                    }

                    await QuestManager.AddQuestProgressWithType(userID, count, provider,
                        conditionMode: QuestConstants.QUEST_CONDITION_OWN_GUARDIANS
                    );

                    while (count-- > 0)
                    {
                        var characterId = await CharacterManager.CreateCharacter(userID, itemId, provider);
                        result.Add(RequestExtension.CharacterObjFromCharacterInfo(await CharacterManager.GetCharacterByID(characterId, provider)));
                    }
                    return (result, resultID, resultType);
                case ItemConstants.GOODS_EQUIPMENT:
                    var equipmentCount = (await EquipmentManager.GetFreeEquipmentByUserID(userID, provider)).Count;
                    if (equipmentCount + count > playerData.EquipmentSlotCnt)
                    {
                        return (null, 0, 0);
                    }

                    var relicCount = (await EquipmentManager.GetFreeRelicByUserID(userID, provider)).Count;
                    if (relicCount + count > playerData.RelicSlotCnt)
                    {
                        return (null, 0, 0);
                    }

                    await QuestManager.AddQuestProgressWithType(userID, count, provider,
                        conditionMode: QuestConstants.QUEST_CONDITION_ACQUIRE_EQUIPMENT
                    );

                    while (count-- > 0)
                    {
                        var equipmentId = await EquipmentManager.CreateEquipment(userID, itemId, provider);
                        var equipmentData = await EquipmentManager.GetEquipmentByID(equipmentId, provider);
                        equipmentData.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipmentData.UID, provider));
                        result.Add(equipmentData);
                    }
                    return (result, resultID, resultType);
                case ItemConstants.GOODS_ITEM:
                    var itemDetail = CSVManager.ItemDetails[itemId];
                    if (itemDetail.type == ItemType.exp_boost)
                    {
                        var boostDetail = CSVManager.BoostData[itemId];
                        await ActivateBoost(userID, boostDetail.type, boostDetail.duration, provider);
                    }
                    else if (itemDetail.type == ItemType.randombox_immediately)
                    {
                        var packageData = CSVManager.Packages.Where(x => x.id == itemDetail.package);
                        foreach (var innerReward in packageData)
                        {
                            var rewardDetail = CSVManager.Rewards.Where(x => x.id == innerReward.rewardId).ToList();
                            var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                            if (nextReward.value != 0)
                            {
                                var insertedReward = await GrantReward(userID, nextReward, provider);
                                if (insertedReward != null)
                                    result.AddRange(insertedReward);
                            }
                            resultID = nextReward.output;
                            resultType = nextReward.type;
                        }
                        break;
                    }

                    await ItemManager.UpdateItem(userID, itemId, count, provider);

                    if (new int[] { 101, 102, 103, 104 }.Contains(itemId))
                    {
                        await QuestManager.AddQuestProgressWithType(userID, count, provider,
                            conditionMode: QuestConstants.QUEST_CONDITION_ACQUIRE_EXP_POTIONS
                        );
                    }
                    break;
                case ItemConstants.GOODS_COSTUME:
                    var costumeCount = (await GetAllCostumes(userID, provider)).Count;
                    if (costumeCount + count > playerData.CostumeSlotCnt)
                    {
                        return (null, 0, 0);
                    }

                    var costume = await EquipmentManager.CreateCostume(userID, itemId, provider);
                    result.Add(CharacterCostumeObj.FromCostumeInfo(costume));
                    return (result, resultID, resultType);
                case ItemConstants.GOODS_LOBBY_BG:
                    await CreateBackground(userID, itemId, provider);
                    break;
                default:
                    await ItemManager.UpdateGoods(userID, itemType, count, provider);
                    itemId = itemType;
                    break;
            }

            result.Add(new RewardItem.Object()
            {
                Count = reward.value,
                ItemId = itemId
            });

            return (result, resultID, resultType);
        }

        public static async Task<MailInfo> AddRewardToMailbox(long userID, RewardData reward, int type, AbstractDataProvider provider, long limit = 0, string description = "", string message = "", long sender = 0, int shop = 0)
        {
            var mail = new MailInfo()
            {
                UserId = userID,
                DescriptionId = description,
                Message = message,
                ItemId = reward.output,
                GoodsType = reward.type,
                Count = reward.value,
                State = 0,
                SenderId = sender,
                MailType = type,
                LimitTime = limit,
                ShopId = shop
            };
            return await provider.Insert("player_mail", mail, new[] { "id" });
        }

        public static async Task<int> GetMailCount(long userID, AbstractDataProvider provider)
        {
            var items = await provider.ExecuteQuery<MailInfo>($"SELECT * FROM player_mail WHERE user_id = {provider.Parameter}", userID);
            return items.Count;
        }

        public static async Task<List<MailInfo>> GetMail(long userID, AbstractDataProvider provider)
        {
            var items = await provider.ExecuteQuery<MailInfo>($"SELECT * FROM player_mail WHERE user_id = {provider.Parameter}", userID);
            return items;
        }

        public static async Task DeleteMail(long userID, int mailId, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM player_mail WHERE user_id = {provider.Parameter} AND id = {provider.Parameter}", userID, mailId);
        }

        public static async Task<int> GetReceivedFriendRequestCount(long userID, AbstractDataProvider provider)
        {
            var requests = await provider.ExecuteQuery<FriendRequestInfo>($"SELECT * FROM friend_requests WHERE receiver_id = {provider.Parameter} AND NOT is_accepted", userID);
            return requests.Count;
        }

        public static async Task<List<FriendRequestInfo>> GetFriends(long userID, AbstractDataProvider provider)
        {
            var requests = await provider.ExecuteQuery<FriendRequestInfo>($"SELECT * FROM friend_requests WHERE sender_id = {provider.Parameter} OR receiver_id = {provider.Parameter}", userID, userID);
            return requests;
        }

        public static async Task<FriendConnectionInfo?> GetFriendConnection(long userID, long targetID, AbstractDataProvider provider)
        {
            var friends = await provider.ExecuteQuery<FriendConnectionInfo>($"SELECT * FROM friend_data WHERE source_id = {provider.Parameter} AND target_id = {provider.Parameter}", userID, targetID);
            if (friends.Count > 0) return friends[0];
            return null;
        }

        public static async Task UpdateFriendLastSend(long userID, long targetID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            var connection = await GetFriendConnection(userID, targetID, provider);
            if (connection == null)
            {
                FriendConnectionInfo item = new()
                {
                    SourceId = userID,
                    TargetId = targetID,
                    LastSendTime = timestamp,
                    LastRepTime = 0
                };
                await provider.Insert("friend_data", item);
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE friend_data SET last_send_time = {provider.Parameter} WHERE source_id = {provider.Parameter} AND target_id = {provider.Parameter}", timestamp, userID, targetID);
            }
        }

        public static async Task UpdateFriendLastRep(long userID, long targetID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            var connection = await GetFriendConnection(userID, targetID, provider);
            if (connection == null)
            {
                FriendConnectionInfo item = new()
                {
                    SourceId = userID,
                    TargetId = targetID,
                    LastRepTime = timestamp,
                    LastSendTime = 0
                };
                await provider.Insert("friend_data", item);
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE friend_data SET last_rep_time = {provider.Parameter} WHERE source_id = {provider.Parameter} AND target_id = {provider.Parameter}", timestamp, userID, targetID);
            }
        }

        public static async Task AddFriendRequest(long senderID, long targetID, AbstractDataProvider provider)
        {
            var item = new FriendRequestInfo()
            {
                SenderId = senderID,
                ReceiverId = targetID,
                IsAccepted = false
            };
            await provider.Insert("friend_requests", item, new[] { "id" });
        }

        public static async Task AcceptFriendRequest(long senderID, long targetID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE friend_requests SET is_accepted = true WHERE sender_id = {provider.Parameter} AND receiver_id = {provider.Parameter}", senderID, targetID);
        }

        public static async Task DeleteFriend(long senderID, long targetID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM friend_requests WHERE sender_id = {provider.Parameter} AND receiver_id = {provider.Parameter}", senderID, targetID);
        }

        public static async Task<bool> AreUsersFriends(long userID, long otherID, AbstractDataProvider provider)
        {
            var friends = (await GetFriends(userID, provider)).Where(x => x.IsAccepted);
            return friends.Any(x => x.SenderId == userID && x.ReceiverId == otherID) || friends.Any(x => x.ReceiverId == userID && x.SenderId == otherID);
        }

        public static async Task<List<SpecialAttendanceInfo>> GetSpecialAttendanceData(long userID, AbstractDataProvider provider)
        {
            var rewards = await provider.ExecuteQuery<SpecialAttendanceInfo>($"SELECT * FROM special_attendance_rewards WHERE user_id = {provider.Parameter}", userID);
            return rewards;
        }

        public static async Task<List<AttendanceInfo>> GetAttendanceDataForMonth(long userID, int month, int year, AbstractDataProvider provider)
        {
            var rewards = await provider.ExecuteQuery<AttendanceInfo>($"SELECT * FROM attendance_rewards WHERE user_id = {provider.Parameter} AND month = {provider.Parameter} AND year = {provider.Parameter}", userID, month, year);
            return rewards;
        }

        public static async Task CompleteSpecialAttendanceData(long userID, int typeID, int day, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            await provider.ExecuteQuery<SpecialAttendanceInfo>($"UPDATE special_attendance_rewards SET update_time = {provider.Parameter}, reward_received = true WHERE user_id = {provider.Parameter} AND type_id = {provider.Parameter} AND attendance_day = {provider.Parameter}", timestamp, userID, typeID, day);
        }

        public static async Task CompleteAttendanceData(long userID, int day, int month, int year, AbstractDataProvider provider)
        {
            await provider.ExecuteQuery<AttendanceInfo>($"UPDATE attendance_rewards SET reward_received = true WHERE user_id = {provider.Parameter} AND day = {provider.Parameter} AND month = {provider.Parameter} AND year = {provider.Parameter}", userID, day, month, year);
        }

        public static async Task<AttendanceInfo> AddAttendanceData(long userID, int day, int month, int year, AbstractDataProvider provider)
        {
            AttendanceInfo item = new()
            {
                UserId = userID,
                Day = day,
                Month = month,
                Year = year,
                StartTime = CSPSUtil.GetMidnightTimestamp(),
                RewardReceived = false
            };
            await provider.Insert("attendance_rewards", item);
            return item;
        }

        public static async Task<SpecialAttendanceInfo> AddSpecialAttendanceData(long userID, SpecialMissionData mission, AbstractDataProvider provider)
        {
            SpecialAttendanceInfo item = new()
            {
                UserId = userID,
                AttendanceDay = mission.day,
                TypeId = mission.id,
                StartTime = CSPSUtil.GetMidnightTimestamp(),
                RewardId = mission.rewardId,
                RewardReceived = false,
                UpdateTime = CSPSUtil.GetTimestamp()
            };
            await provider.Insert("special_attendance_rewards", item);

            return item;
        }

        public static async Task<MagicShopInfo> GetMagicShopData(long userID, AbstractDataProvider provider)
        {
            var shop = await provider.ExecuteQuery<MagicShopInfo>($"SELECT * FROM magic_shop WHERE user_id = {provider.Parameter}", userID);
            var shopData = shop[0];
            if (shopData.UpdateTime < CSPSUtil.GetShortTimestamp())
            {
                await UpdateMagicShopData(userID, provider);
                shop = await provider.ExecuteQuery<MagicShopInfo>($"SELECT * FROM magic_shop WHERE user_id = {provider.Parameter}", userID);
            }
            return shop[0];
        }

        public static async Task<List<MagicShopSlotInfo>> GetMagicShopSlots(long userID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<MagicShopSlotInfo>($"SELECT * FROM magic_shop_slots WHERE user_id = {provider.Parameter}", userID);
            return result;
        }

        public static async Task<MagicShopSlotInfo?> GetMagicShopSlot(long userID, int slot, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<MagicShopSlotInfo>($"SELECT * FROM magic_shop_slots WHERE user_id = {provider.Parameter} AND slot_number = {provider.Parameter}", userID, slot);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<MagicShopEquipmentInfo>> GetMagicShopEquipment(long userID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<MagicShopEquipmentInfo>($"SELECT * FROM magic_shop_equipment WHERE user_id = {provider.Parameter}", userID);
            return result;
        }

        public static async Task CreateMagicShopData(long userID, AbstractDataProvider provider)
        {
            await provider.ExecuteQuery<MagicShopInfo>($"INSERT INTO magic_shop (user_id, slot_count, update_time, shop_level) VALUES ({provider.Parameter}, 4, 0, 0)", userID);
            await UpdateMagicShopData(userID, provider);
        }

        public static async Task AddMagicShopSlot(long userID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE magic_shop SET slot_count = slot_count + 1 WHERE user_id = {provider.Parameter}", userID);
            var shop = (await provider.ExecuteQuery<MagicShopInfo>($"SELECT * FROM magic_shop WHERE user_id = {provider.Parameter}", userID))[0];
            var userDetail = await GetGameUserByUserID(userID, provider);
            var shopLevel = Math.Clamp(userDetail.Level / 12, 0, 7);
            var rewardID = 11000 + (1000 * shopLevel);
            await SetMagicShopSlot(userID, rewardID, shop.SlotCount - 1, provider);
        }

        public static async Task SetMagicShopSlotPurchased(long userID, int slot, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE magic_shop_slots SET purchased = true WHERE user_id = {provider.Parameter} AND slot_number = {provider.Parameter}", userID, slot);
        }

        public static async Task UpdateMagicShopData(long userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.ToShortTimestamp(CSPSUtil.GetNextShopTimestamp());
            await provider.ExecuteQueryNoResult($"UPDATE magic_shop SET update_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", timestamp, userID);
            await provider.ExecuteQueryNoResult($"DELETE FROM magic_shop_equipment WHERE user_id = {provider.Parameter}", userID);
            await provider.ExecuteQueryNoResult($"DELETE FROM magic_shop_slots WHERE user_id = {provider.Parameter}", userID);

            // set slots.
            var shop = (await provider.ExecuteQuery<MagicShopInfo>($"SELECT * FROM magic_shop WHERE user_id = {provider.Parameter}", userID))[0];
            var userDetail = await GetGameUserByUserID(userID, provider);
            var shopLevel = Math.Clamp(userDetail.Level / 12, 0, 7);
            var rewardID = 11000 + (1000 * shopLevel);
            for(var index = 0; index < shop.SlotCount; index++)
            {
                await SetMagicShopSlot(userID, rewardID, index, provider);
            }
        }

        public static async Task SetMagicShopSlot(long userID, int rewardID, int slot, AbstractDataProvider provider)
        {
            var rewardDetail = CSVManager.Rewards.Where(x => x.id == rewardID).ToList();
            var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
            if (nextReward.value != 0)
            {
                var slotData = await provider.Insert("magic_shop_slots", new MagicShopSlotInfo()
                {
                    UserID = userID,
                    SlotNumber = slot,
                    RewardType = nextReward.type,
                    RewardID = nextReward.output,
                    RewardValue = nextReward.value,
                    Purchased = false
                });

                if (slotData.RewardType == ItemConstants.GOODS_EQUIPMENT)
                {
                    // equipment affixes are pre-rolled.
                    var existingOptions = new List<int>();
                    var equipmentDetail = CSVManager.Equipment[slotData.RewardID];

                    var prefixType = 0;
                    var prefixValue = 0;
                    if (CSPSUtil.RandomChoice(equipmentDetail.prefixRate))
                    {
                        var prefixOption = CSPSUtil.GetRandomItem(equipmentDetail.PropertyOptions, x => 1);
                        prefixType = prefixOption.target;
                        prefixValue = Random.Shared.Next(prefixOption.min, prefixOption.max + 1);
                        var property = new MagicShopEquipmentInfo()
                        {
                            UserID = userID,
                            SlotNumber = slot,
                            PropertySlot = -1,
                            OptType = prefixType,
                            OptValue = prefixValue
                        };
                        await provider.Insert("magic_shop_equipment", property);
                    }

                    var affixCount = CSPSUtil.GetRandomItem(equipmentDetail.Rates, x => x.weight).count;
                    for (var affix = 0; affix < affixCount; affix++)
                    {
                        var filteredOptions = equipmentDetail.PropertyOptions.Where(x => !existingOptions.Contains(x.target) && x.target != prefixType);
                        var propertyOption = CSPSUtil.GetRandomItem(filteredOptions, x => 1);
                        var property = new MagicShopEquipmentInfo()
                        {
                            UserID = userID,
                            SlotNumber = slot,
                            PropertySlot = affix,
                            OptType = propertyOption.target,
                            OptValue = Random.Shared.Next(propertyOption.min, propertyOption.max + 1)
                        };
                        await provider.Insert("magic_shop_equipment", property);
                        existingOptions.Add(propertyOption.target);
                    }
                }
            }
        }

        public static async Task<List<UserBoostInfo>> GetActiveBoosts(long userID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<UserBoostInfo>($"SELECT * FROM player_boosts WHERE user_id = {provider.Parameter} AND end_time >= {provider.Parameter}", userID, CSPSUtil.GetShortTimestamp());
            return results;
        }

        public static async Task<UserBoostInfo?> GetPlayerBoost(long userID, int type, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<UserBoostInfo>($"SELECT * FROM player_boosts WHERE user_id = {provider.Parameter} AND boost_type = {provider.Parameter}", userID, type);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task ActivateBoost(long userID, int type, int duration, AbstractDataProvider provider)
        {
            var booster = await GetPlayerBoost(userID, type, provider);
            var timestamp = CSPSUtil.GetShortTimestamp();
            if (booster == null)
            {
                await provider.Insert("player_boosts", new UserBoostInfo()
                {
                    UserId = userID,
                    BoostType = type,
                    StartTime = timestamp,
                    EndTime = timestamp + duration
                });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE player_boosts SET start_time = {provider.Parameter}, end_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND boost_type = {provider.Parameter}", timestamp, timestamp + duration, userID, type);
            }
        }

        public static async Task SetExperience(long userID, int level, int experience, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE game_users SET level = {provider.Parameter}, exp = {provider.Parameter} WHERE user_id = {provider.Parameter}", level, experience, userID);
        }

        public static async Task SetTickets(long userID, int pve, int pvp, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE goods SET pve_ticket = {provider.Parameter}, pvp_ticket = {provider.Parameter} WHERE user_id = {provider.Parameter}", pve, pvp, userID);
        }

        public static async Task AddTickets(long userID, int pve, int pvp, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE goods SET pve_ticket = pve_ticket + {provider.Parameter}, pvp_ticket = pvp_ticket + {provider.Parameter} WHERE user_id = {provider.Parameter}", pve, pvp, userID);
        }

        public static async Task AddSummonPoints(long userID, int amount, AbstractDataProvider provider)
        {
            var pts = await GetSummonPointsByUserID(userID, provider);
            var max = CSVManager.GameData[(GameConstants.GAME_DATA_SUMMON_POINT_TOTAL, 0)].value01;
            var total = Math.Clamp(pts.SummonPoint + amount, 0, max);
            await provider.ExecuteQueryNoResult($"UPDATE summon_data SET summon_point = {provider.Parameter} WHERE user_id = {provider.Parameter}", total, userID);
        }

        public static async Task SetSummonPoints(long userID, int amount, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE summon_data SET summon_point = {provider.Parameter} WHERE user_id = {provider.Parameter}", amount, userID);
        }

        public static async Task<List<GameUserInfo>> SampleUsers(long userID, AbstractDataProvider provider)
        {
            var sampledUsers = await provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE user_id != {provider.Parameter} ORDER BY last_login_time LIMIT 100", userID);
            if (sampledUsers.Count < 5)
            {
                return sampledUsers;
            }
            return sampledUsers.OrderBy(x => Random.Shared.Next()).Take(5).ToList();
        }

        public static async Task<List<CostumeInfo>> GetAllCostumes(long userID, AbstractDataProvider provider)
        {
            var costumes = await provider.ExecuteQuery<CostumeInfo>($@"
SELECT costumes.*, COALESCE(character_costume.character_id, 0) AS equipped_character_id
FROM costumes 
LEFT JOIN character_costume
ON costumes.uid = character_costume.costume_id
WHERE owner_id = {provider.Parameter}", userID);
            return costumes;
        }

        public static async Task<List<BackgroundObj>> GetAllBackgrounds(long userID, AbstractDataProvider provider)
        {
            var backgrounds = await provider.ExecuteQuery<BackgroundInfo>($"SELECT * FROM backgrounds WHERE owner_id = {provider.Parameter}", userID);
            var result = new List<BackgroundObj>();
            foreach (var background in backgrounds)
            {
                result.Add(new()
                {
                    ID = background.ID,
                    BgUse = background.InUse ? 1 : 0,
                    InsertTime = background.InsertTime
                });
            }
            return result;
        }

        public static async Task<BackgroundInfo> CreateBackground(long userID, int backgroundID, AbstractDataProvider provider)
        {
            return await provider.Insert("backgrounds", new BackgroundInfo()
            {
                OwnerId = userID,
                ID = backgroundID,
                InUse = false,
                InsertTime = CSPSUtil.GetTimestamp()
            }, new string[] { "uid" });
        }

        public static async Task<List<CollectionRewardInfo>> GetOwnedCollectionRewards(long userID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<CollectionRewardInfo>($"SELECT * FROM collection_rewards WHERE user_id = {provider.Parameter}", userID);
            return results;
        }

        public static async Task<List<CollectionRewardInfo>> GetPendingCollectionRewards(long userID, AbstractDataProvider provider)
        {
            var pending = new List<CollectionRewardInfo>();

            var received = await GetOwnedCollectionRewards(userID, provider);
            var collected = await CharacterManager.GetCollectionInfo(userID, provider);
            foreach (var coll in CSVManager.CollectionRewards.Where(x => !received.Any(y => y.CollectionID == x.id)))
            {
                bool hasAll = true;
                foreach (var group in coll.charGroups)
                {
                    var matchingCharacters = CSVManager.Characters.Values.Where(x => x.groupId == group).Select(x => x.id).ToList();
                    if (group != 0 && !collected.Any(x => matchingCharacters.Contains(x.ID)))
                        hasAll = false;
                }
                if (hasAll)
                {
                    pending.Add(new()
                    {
                        CollectionID = coll.id
                    });
                }
            }

            return pending;
        }

        public static async Task<int> GetPendingCollectionRewardCount(long userID, AbstractDataProvider provider)
        {
            return (await GetPendingCollectionRewards(userID, provider)).Count;
        }

        public static async Task SetReceivedCollectionReward(long userID, int collection, AbstractDataProvider provider)
        {
            await provider.Insert("collection_rewards", new CollectionRewardInfo()
            {
                UserID = userID,
                CollectionID = collection
            });
        }

        public static async Task AddSlots(long userID, string type, int slots, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE game_users SET {type}_slot_cnt = {type}_slot_cnt + {provider.Parameter} WHERE user_id = {provider.Parameter}", slots, userID);
        }

        public static async Task<List<PurchaseInfo>> GetShopPurchases(long userID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<PurchaseInfo>($"SELECT * FROM shop_purchases WHERE user_id = {provider.Parameter}", userID);
            return results;
        }

        public static async Task<PurchaseInfo?> GetShopPurchaseInfo(long userID, int shopID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<PurchaseInfo>($"SELECT * FROM shop_purchases WHERE user_id = {provider.Parameter} AND shop_id = {provider.Parameter}", userID, shopID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task RefreshShopPurchaseLimits(long userID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE shop_purchases SET purchase_count = 0, renewal_time = 0 WHERE user_id = {provider.Parameter} AND renewal_time < {provider.Parameter} AND renewal_time != 0", userID, CSPSUtil.GetTimestamp());
        }

        public static async Task AddShopPurchaseLimitCount(long userID, ShopData shop, AbstractDataProvider provider)
        {
            var limit = await GetShopPurchaseInfo(userID, shop.id, provider);
            if (limit == null)
            {
                await provider.Insert("shop_purchases", new PurchaseInfo()
                {
                    UserID = userID,
                    ShopID = shop.id,
                    PurchaseCount = 1,
                    PurchaseTime = CSPSUtil.GetTimestamp(),
                    RenewalTime = CSPSUtil.GetShopRenewalTimestamp(shop.purchaseLimit)
                });
            }
            else
            {
                var renewal = CSPSUtil.GetShopRenewalTimestamp(shop.purchaseLimit);
                await provider.ExecuteQueryNoResult($"UPDATE shop_purchases SET purchase_count = purchase_count + 1, purchase_time = {provider.Parameter}, renewal_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND shop_id = {provider.Parameter}", CSPSUtil.GetTimestamp(), renewal, userID, shop.id);
            }
        }

        public static async Task<List<CollectionPostRankInfo>> GetCollectionBoardPostings(int groupID, int attackRange, CollectionSortType sortType, int lastIndex, AbstractDataProvider provider)
        {
            return sortType switch
            {
                CollectionSortType.NEWEST => await GetNewestCollectionBoardPostings(groupID, attackRange, lastIndex, provider),
                CollectionSortType.BEST => await GetBestCollectionBoardPostings(groupID, attackRange, lastIndex, provider),
                _ => new List<CollectionPostRankInfo>()
            };
        }

        private static async Task<List<CollectionPostRankInfo>> GetBestCollectionBoardPostings(int groupID, int attackRange, int lastIndex, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<CollectionPostRankInfo>(@$"
SELECT collection_posts.*, game_users.nickname, game_users.level, collection_posts_likes_count.like_count, collection_posts_likes_rank.rank
FROM collection_posts
INNER JOIN game_users ON game_users.user_id = collection_posts.user_id
INNER JOIN collection_posts_likes_count ON collection_posts_likes_count.post_id = collection_posts.post_id
INNER JOIN collection_posts_likes_rank ON collection_posts_likes_rank.post_id = collection_posts.post_id
WHERE collection_posts.group_id = {provider.Parameter}
AND collection_posts.range_id = {provider.Parameter}
AND collection_posts_likes_rank.rank > {provider.Parameter}
ORDER BY collection_posts_likes_rank.rank ASC
LIMIT 20", groupID, attackRange, lastIndex);
        }

        private static async Task<List<CollectionPostRankInfo>> GetNewestCollectionBoardPostings(int groupID, int attackRange, int lastIndex, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<CollectionPostRankInfo>(@$"
SELECT collection_posts.*, game_users.nickname, game_users.level, collection_posts_likes_count.like_count, collection_posts_likes_rank.rank
FROM collection_posts
INNER JOIN game_users ON game_users.user_id = collection_posts.user_id
INNER JOIN collection_posts_likes_count ON collection_posts_likes_count.post_id = collection_posts.post_id
INNER JOIN collection_posts_likes_rank ON collection_posts_likes_rank.post_id = collection_posts.post_id
WHERE collection_posts.group_id = {provider.Parameter}
AND collection_posts.range_id = {provider.Parameter}
AND (collection_posts.post_id < {provider.Parameter} OR 0 = {provider.Parameter})
ORDER BY collection_posts.post_id DESC
LIMIT 20", groupID, attackRange, lastIndex, lastIndex);
        }

        public static async Task<List<CollectionLikeInfo>> GetCollectionBoardLikes(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<CollectionLikeInfo>($"SELECT * FROM collection_likes WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task<int> GetCollectionBoardCount(int groupID, int attackRange, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<DBCount>(@$"
SELECT COUNT(*) AS count
FROM collection_grades
WHERE collection_grades.group_id = {provider.Parameter}
AND collection_grades.range_id = {provider.Parameter}", groupID, attackRange);
            return result[0].Count;
        }

        public static async Task<CollectionPostInfo?> GetCollectionBoardPosting(int postID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CollectionPostInfo>(@$"
SELECT *
FROM collection_posts
WHERE post_id = {provider.Parameter}", postID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<int> GetCollectionBoardLikeCount(int postID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<DBCount>(@$"
SELECT like_count AS count
FROM collection_posts_likes_count
WHERE collection_posts_likes_count.post_id = {provider.Parameter}", postID);
            return result[0].Count;
        }

        public static async Task<float> GetCollectionBoardGrade(int groupID, int attackRange, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<DBAverage>(@$"
SELECT AVG(grade) AS average
FROM collection_grades
WHERE collection_grades.group_id = {provider.Parameter}
AND collection_grades.range_id = {provider.Parameter}", groupID, attackRange);
            return result[0].Average;
        }

        public static async Task<int> GetCollectionBoardEnd(int groupID, int attackRange, CollectionSortType sortType, AbstractDataProvider provider)
        {
            return sortType switch
            {
                CollectionSortType.NEWEST => await GetNewestCollectionBoardEnd(groupID, attackRange, provider),
                CollectionSortType.BEST => await GetBestCollectionBoardEnd(groupID, attackRange, provider),
                _ => 0
            };
        }

        private static async Task<int> GetBestCollectionBoardEnd(int groupID, int attackRange, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CollectionPostRankInfo>(@$"
SELECT collection_posts.*, collection_posts_likes_rank.rank
FROM collection_posts
INNER JOIN collection_posts_likes_rank ON collection_posts_likes_rank.post_id = collection_posts.post_id
WHERE collection_posts.group_id = {provider.Parameter}
AND collection_posts.range_id = {provider.Parameter}
ORDER BY collection_posts_likes_rank.rank DESC
LIMIT 1", groupID, attackRange);
            return result.FirstOrDefault()?.PostID ?? 0;
        }

        private static async Task<int> GetNewestCollectionBoardEnd(int groupID, int attackRange, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CollectionPostRankInfo>(@$"
SELECT collection_posts.*
FROM collection_posts
WHERE collection_posts.group_id = {provider.Parameter}
AND collection_posts.range_id = {provider.Parameter}
ORDER BY collection_posts.post_id ASC
LIMIT 1", groupID, attackRange);
            return result.FirstOrDefault()?.PostID ?? 0;
        }

        public static async Task<CollectionGradeInfo?> GetMyBoardRating(long userID, int groupID, int attackRange, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CollectionGradeInfo>($"SELECT * FROM collection_grades WHERE user_id = {provider.Parameter} AND group_id = {provider.Parameter} AND range_id = {provider.Parameter}", userID, groupID, attackRange);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<CollectionPostInfo?> GetMyBoardPosting(long userID, int groupID, int attackRange, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CollectionPostInfo>($"SELECT * FROM collection_posts WHERE user_id = {provider.Parameter} AND group_id = {provider.Parameter} AND range_id = {provider.Parameter}", userID, groupID, attackRange);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<CollectionPostInfo?> GetMyBoardLike(long userID, int postID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CollectionPostInfo>($"SELECT * FROM collection_likes WHERE user_id = {provider.Parameter} AND post_id = {provider.Parameter}", userID, postID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<int> UpdateCollectionBoardPosting(long userID, int groupID, int attackRange, string comment, int characterID, AbstractDataProvider provider)
        {
            var myPosting = await GetMyBoardPosting(userID, groupID, attackRange, provider);
            if (myPosting != null)
            {
                await provider.ExecuteQueryNoResult($"UPDATE collection_posts SET comment = {provider.Parameter}, character_id = {provider.Parameter} WHERE post_id = {provider.Parameter}", comment, myPosting.PostID);
            }
            else
            {
                myPosting = await provider.Insert("collection_posts", new CollectionPostInfo()
                {
                    UserID = userID,
                    GroupID = groupID,
                    RangeID = attackRange,
                    CharacterID = characterID,
                    Comment = comment,
                    InsertTime = CSPSUtil.GetTimestamp()
                }, new[] { "post_id" });
            }
            return myPosting.PostID;
        }

        public static async Task UpdateCollectionBoardLike(long userID, int postID, bool liked, AbstractDataProvider provider)
        {
            var myLike = await GetMyBoardLike(userID, postID, provider);
            if (myLike != null)
            {
                await provider.ExecuteQueryNoResult($"UPDATE collection_likes SET is_liked = {provider.Parameter} WHERE post_id = {provider.Parameter} AND user_id = {provider.Parameter}", liked, postID, userID);
            }
            else
            {
                await provider.Insert("collection_likes", new CollectionLikeInfo()
                {
                    UserID = userID,
                    PostID = postID,
                    IsLiked = liked
                });
            }
        }

        public static async Task UpdateCollectionBoardRating(long userID, int groupID, int attackRange, int rating, AbstractDataProvider provider)
        {
            var myLike = await GetMyBoardRating(userID, groupID, attackRange, provider);
            if (myLike != null)
            {
                await provider.ExecuteQueryNoResult($"UPDATE collection_grades SET grade = {provider.Parameter} WHERE user_id = {provider.Parameter} AND group_id = {provider.Parameter} AND range_id = {provider.Parameter}", rating, userID, groupID, attackRange);
            }
            else
            {
                await provider.Insert("collection_grades", new CollectionGradeInfo()
                {
                    UserID = userID,
                    Grade = rating,
                    GroupID = groupID,
                    RangeID = attackRange
                });
            }
        }

        public static async Task DeleteCollectionBoardPosting(int postID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM collection_likes WHERE post_id = {provider.Parameter}", postID);
            await provider.ExecuteQueryNoResult($"DELETE FROM collection_posts WHERE post_id = {provider.Parameter}", postID);
        }

        public static async Task OpenAwakenDungeon(long userID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE game_users SET awaken_dungeon_open = true WHERE user_id = {provider.Parameter}", userID);
        }
    }
}