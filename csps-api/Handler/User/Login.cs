using CSPS.Data.CSV;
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
        public override async Task<AbstractResponse<LoginResponse>> HandleRequest(AbstractRequest<LoginRequest> request, AbstractDataProvider provider)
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
            await UserManager.CreateOrUpdateHiveUser(RequestExtension.HiveUserFromLoginRequest(request.Data.Params), provider);
            var isNewUser = await UserManager.CreateOrUpdateGameUser(RequestExtension.HiveUserFromLoginRequest(request.Data.Params), provider);

            var gameUser = await UserManager.GetGameUserByHiveID(request.Data.Params.PlayerID, provider);
            var gameToken = AuthManager.DoAuthExchange(request.Data.Params.AccessToken, gameUser);

            if (string.IsNullOrEmpty(gameUser.Nickname)) isNewUser = true;

            var userInfo = new CombinedUserInfo(await UserManager.GetHiveUser(request.Data.Params.PlayerID, provider), gameUser);
            var guildInfo = new GuildUserInfo(userInfo, await GuildManager.GetGuildInfoByUserID(gameUser.UserID, provider));
            var characters = await CharacterManager.GetCharacters(gameUser.UserID, provider);
            var dungeonLimits = await DungeonManager.GetDungeonLimitsByUserID(gameUser.UserID, provider);
            var nexus = await NexusManager.GetNexusInfoByUserID(gameUser.UserID, provider);
            var nexusInfo = new CombinedNexusInfo(nexus, await NexusManager.GetNexusBuffsByNexusUID(nexus.UID, provider));
            var objectBuffs = ObjectBuffInfo.FromList(await BattleManager.GetObjectBuffsByUserID(gameUser.UserID, provider));
            var itemInventory = await ItemManager.GetItemsByUserID(gameUser.UserID, provider);

            var equipmentList = await EquipmentManager.GetEquipmentByUserID(gameUser.UserID, provider);
            foreach(var equipment in equipmentList)
            {
                equipment.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipment.UID, provider));
            }

            var characterEquipment = await CharacterManager.GetCharacterEquipmentByUserID(gameUser.UserID, provider);
            var tutorials = await QuestManager.GetCompletedTutorialsByUserID(gameUser.UserID, provider);
            var quests = await QuestManager.GetQuestProgressByUserID(gameUser.UserID, provider);
            var summonPoints = await UserManager.GetSummonPointsByUserID(gameUser.UserID, provider);

            var chapterRewards = await DungeonManager.GetChapterStarRewards(gameUser.UserID, provider);

            var seasonList = await BattleManager.GetActiveBattleSeasons(provider);

            var guildMemberInfo = await GuildManager.GetGuildMemberInfo(gameUser.UserID, provider);

            var costumes = await UserManager.GetAllCostumes(gameUser.UserID, provider);

            var difficultyRewardList = await DungeonManager.GetAcquiredDifficultyRewards(gameUser.UserID, provider);

            var freeSummonData = await ItemManager.GetFreeSummonList(gameUser.UserID, provider);
            var freeSummonLog = new List<FreeSummonLog>();
            foreach(var summon in freeSummonData)
            {
                freeSummonLog.Add(new() { Id = summon.SummonId, FreeSummonTime = summon.NextFreeSummonTime });
            }

            var specialMissionCompletions = await MissionManager.GetCompletedSpecialMissions(gameUser.UserID, provider);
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

            var specialMissionProgress = await MissionManager.GetRewardReadySpecialMissions(gameUser.UserID, provider);
            foreach (var mission in specialMissionProgress)
            {
                specialMissionLog.Add(new()
                {
                    MissionId = mission.MissionId,
                    RewardId = 0,
                    ClearValue = mission.Progress
                });
            }

            var backgrounds = await UserManager.GetAllBackgrounds(gameUser.UserID, provider);

            // update LOGIN quest before re-fetching daily quests
            await QuestManager.SetQuestProgressWithType(gameUser.UserID, 1, provider, conditionMode: QuestConstants.QUEST_CONDITION_DAILY_LOGIN);

            var dailyQuests = await QuestManager.GetAllDailyQuests(gameUser.UserID, provider);

            // enforce battle user creation.
            var battleSeason = (await BattleManager.GetActiveBattleSeasons(provider)).First(x => x.ID == 2);
            await BattleManager.EnsurePlayerBattleData(gameUser.UserID, battleSeason.Idx, provider);

            // grant pending battle rewards.
            var pendingRewards = await BattleManager.GetPendingBattleRewards(gameUser.UserID, provider);
            foreach (var reward in pendingRewards)
            {
                // calculate season reward from grade and rank
                var seasonGrade = CSVManager.PvPGrades.FirstOrDefault(x => x.id == PVP_GRADE_TYPE.PVP && x.minScore <= reward.CalculateScore && x.maxScore >= reward.CalculateScore);
                var gradeReward = CSVManager.PvPRewards.FirstOrDefault(x => x.type == PVP_GRADE_TYPE.PVP && x.grade == seasonGrade?.grade);
                if (gradeReward == null) gradeReward = CSVManager.PvPRewards.First(x => x.type == PVP_GRADE_TYPE.PVP && x.grade == 10);

                var seasonRank = CSVManager.PvPRewards.FirstOrDefault(x => x.type == PVP_GRADE_TYPE.PVP && x.grade == 0 && x.minRank <= reward.CalculateRank && x.maxRank >= reward.CalculateRank);
                if (seasonRank == null) seasonRank = CSVManager.PvPRewards.First(x => x.type == PVP_GRADE_TYPE.PVP && x.grade == 0 && x.minRank == 0);

                // grant grade reward
                foreach (var rewardID in gradeReward.rewards)
                {
                    if (rewardID == 0) continue;
                    var rewardDetail = CSVManager.Rewards.Where(x => x.id == rewardID).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        await UserManager.AddRewardToMailbox(
                            gameUser.UserID, nextReward, ItemConstants.MAIL_TYPE_PRESENT, provider,
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "rankgame_0049"
                        );
                    }
                }

                // grant rank reward
                foreach (var rewardID in seasonRank.rewards)
                {
                    if (rewardID == 0) continue;
                    var rewardDetail = CSVManager.Rewards.Where(x => x.id == rewardID).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        await UserManager.AddRewardToMailbox(
                            gameUser.UserID, nextReward, ItemConstants.MAIL_TYPE_PRESENT, provider,
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "rankgame_0050"
                        );
                    }
                }
            }
            await BattleManager.CompletePendingBattleRewards(gameUser.UserID, provider);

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
                    StoryRemainReward = await UserManager.GetPendingCollectionRewardCount(gameUser.UserID, provider)
                }
            };
        }
    }
}