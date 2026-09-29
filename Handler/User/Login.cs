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
            UserManager.CreateOrUpdateHiveUser(new(request.Data.Params), provider);
            var isNewUser = UserManager.CreateOrUpdateGameUser(new(request.Data.Params), provider);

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
            var quests = QuestManager.GetQuestAchievementsByUserID(gameUser.UserID, provider);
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

            var specialMissionCompletions = MissionManager.GetInProgressSpecialMissions(gameUser.UserID, provider);
            var specialMissionLog = new List<SpecialMissionLogObj>();
            foreach (var mission in specialMissionCompletions)
            {
                var missionData = CSVManager.SpecialMissions.FindAll(x => x.id == mission.MissionId);
                var completedMissionData = CSVManager.SpecialMissions.FindAll(x => x.id == mission.MissionId && x.clearValue <= mission.Progress && x.clearValue >= mission.LastRewardReceived);
                specialMissionLog.Add(new()
                {
                    MissionId = mission.MissionId,
                    RewardId = completedMissionData.Count > 0 ? completedMissionData[0].rewardId : 0,
                    ClearValue = mission.Progress
                });
            }

            var backgrounds = UserManager.GetAllBackgrounds(gameUser.UserID, provider);

            var dailyProgress = MissionManager.GetDailyQuestProgress(gameUser.UserID, provider);
            var dailyQuests = new List<DailyQuestObj>();
            foreach(var quest in dailyProgress)
            {
                var reward = CSVManager.DailyQuests[quest.QuestID].rewardId;

                dailyQuests.Add(new()
                {
                    ID = quest.QuestID,
                    RewardId = quest.IsCleared ? 0 : reward,
                    ConditionValue = quest.Progress,
                    InsertTime = quest.InsertTime
                });
            }

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                UserID = gameUser.UserID,
                Result = new()
                {
                    UserInfo = userInfo,
                    GuildUser = guildInfo,
                    CharList = CharacterObj.FromCharacterInfo(characters),
                    DungeonEnterLimitList = dungeonLimits,
                    Nexus = nexusInfo,
                    ObjectBuffs = objectBuffs,
                    ItemInventoryList = itemInventory,
                    TotalEquipmentList = equipmentList,
                    CharEquipmentList = characterEquipment,
                    TutorialList = tutorials,
                    QuestAchievementList = quests,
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