using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using GenHTTP.Engine.Shared.Types;
using System.Collections.Generic;
using System.Linq;

namespace CSPS.Handler
{
    public class Login : GenericHandler<LoginRequest, LoginResponse>
    {
        public override AbstractResponse<LoginResponse> HandleRequest(AbstractRequest<LoginRequest> request, AbstractDataProvider provider)
        {
            // handle authentication/token-exchange
            // this new game token will be sent back to the client as the new access token.
            if (AuthManager.DecodeHiveToken(request.Data.Params.AccessToken).User_Id != request.Data.Params.PlayerID)
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.AUTH_V4_ERROR
                };
            }

            // create or update Hive and Game users
            UserManager.CreateOrUpdateHiveUser(RequestExtension.HiveUserFromLoginRequest(request.Data.Params), provider);
            var isNewUser = UserManager.CreateOrUpdateGameUser(RequestExtension.HiveUserFromLoginRequest(request.Data.Params), provider);

            var gameUser = UserManager.GetGameUserByHiveID(request.Data.Params.PlayerID, provider);
            var gameToken = AuthManager.DoAuthExchange(request.Data.Params.AccessToken, gameUser);

            if (string.IsNullOrEmpty(gameUser.Nickname)) isNewUser = true;

            var userInfo = new CombinedUserInfo(UserManager.GetHiveUser(request.Data.Params.PlayerID, provider), gameUser);
            var guildInfo = new GuildUserInfo(userInfo, GuildManager.GetGuildInfoByUserID(gameUser.UserID, provider));
            var characters = CharacterManager.GetCharacters(gameUser.UserID, provider);
            var dungeonLimits = DungeonManager.GetDungeonLimitsByUserID(gameUser.UserID, provider);
            var nexus = NexusManager.GetNexusInfoByUserID(gameUser.UserID, provider);
            var nexusInfo = new CombinedNexusInfo(nexus, NexusManager.GetNexusBuffsByNexusUID(nexus.UID, provider));
            var objectBuffs = ObjectBuffInfo.FromList(BattleManager.GetObjectBuffsByUserID(gameUser.UserID, provider));
            var itemInventory = ItemManager.GetItemsByUserID(gameUser.UserID, provider);

            var equipmentList = EquipmentManager.GetEquipmentByUserID(gameUser.UserID, provider);
            foreach(var equipment in equipmentList)
            {
                equipment.SetSubProperties(EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipment.UID, provider));
            }

            var characterEquipment = CharacterManager.GetCharacterEquipmentByUserID(gameUser.UserID, provider);
            var tutorials = QuestManager.GetCompletedTutorialsByUserID(gameUser.UserID, provider);
            var quests = QuestManager.GetQuestProgressByUserID(gameUser.UserID, provider);
            var summonPoints = UserManager.GetSummonPointsByUserID(gameUser.UserID, provider);

            var chapterRewards = DungeonManager.GetChapterStarRewards(gameUser.UserID, provider);

            var seasonList = BattleManager.GetActiveBattleSeasons(provider);

            var guildMemberInfo = GuildManager.GetGuildMemberInfo(gameUser.UserID, provider);

            var costumes = UserManager.GetAllCostumes(gameUser.UserID, provider);

            var difficultyRewardList = DungeonManager.GetAcquiredDifficultyRewards(gameUser.UserID, provider);

            var freeSummonData = ItemManager.GetFreeSummonList(gameUser.UserID, provider);
            var freeSummonLog = new List<FreeSummonLog>();
            foreach(var summon in freeSummonData)
            {
                freeSummonLog.Add(new() { Id = summon.SummonId, FreeSummonTime = summon.NextFreeSummonTime });
            }

            var specialMissionCompletions = MissionManager.GetCompletedSpecialMissions(gameUser.UserID, provider);
            var specialMissionLog = new List<SpecialMissionLogObj>();
            foreach (var mission in specialMissionCompletions)
            {
                var completedMissionData = CSVManager.SpecialMissions.FirstOrDefault(x => x.id == mission.MissionId && x.clearValue == mission.ClearValue);
                specialMissionLog.Add(new()
                {
                    MissionId = mission.MissionId,
                    RewardId = completedMissionData.rewardId,
                    ClearValue = mission.ClearValue
                });
            }

            var specialMissionProgress = MissionManager.GetRewardReadySpecialMissions(gameUser.UserID, provider);
            foreach (var mission in specialMissionProgress)
            {
                specialMissionLog.Add(new()
                {
                    MissionId = mission.MissionId,
                    RewardId = 0,
                    ClearValue = mission.Progress
                });
            }

            var backgrounds = UserManager.GetAllBackgrounds(gameUser.UserID, provider);

            // update LOGIN quest before re-fetching daily quests
            QuestManager.SetQuestProgressWithType(gameUser.UserID, 1, provider, conditionMode: QuestConstants.QUEST_CONDITION_DAILY_LOGIN);

            var dailyQuests = QuestManager.GetAllDailyQuests(gameUser.UserID, provider);

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                UserID = gameUser.UserID,
                Result = new()
                {
                    UserInfo = userInfo,
                    GuildUser = guildInfo,
                    CharList = RequestExtension.CharacterObjFromCharacterInfo(characters),
                    DungeonEnterLimitList = DungeonEnterLimitLogObj.FromInfo(dungeonLimits),
                    Nexus = nexusInfo,
                    ObjectBuffs = objectBuffs,
                    ItemInventoryList = itemInventory,
                    TotalEquipmentList = equipmentList,
                    CharEquipmentList = characterEquipment,
                    TutorialList = tutorials,
                    QuestAchievementList = QuestProgressObj.FromQuestInfo(quests),
                    DungeonChapterStarRewardList = chapterRewards,
                    BattleSeasonList = seasonList,
                    CryptKey = "vmfhwprxmdptmWkd",
                    CryptIV = "zjaxntmgmdgofkUP",
                    CountryCode = userInfo.Country,
                    SummonPoint = summonPoints.SummonPoint,
                    FivestarSelectPoint = summonPoints.FivestarSelectPoint,
                    LegendaryCombinationSelectPoint = summonPoints.LegendaryCombinationSelectPoint,
                    NewUser = isNewUser,
                    SessionKey = gameToken,
                    BlueSword = guildMemberInfo.BlueSword,
                    RedSword = guildMemberInfo.RedSword,
                    CostumeList = CharacterCostumeObj.FromCostumeInfo(costumes),
                    DungeonSrankRewardList = difficultyRewardList,
                    CharSummonLogList = freeSummonLog,
                    SpecialMissionLogList = specialMissionLog,
                    BackgroundList = backgrounds,
                    DailyQuestList = dailyQuests,
                    StoryRemainReward = UserManager.GetPendingCollectionRewardCount(gameUser.UserID, provider)
                }
            };
        }
    }
}