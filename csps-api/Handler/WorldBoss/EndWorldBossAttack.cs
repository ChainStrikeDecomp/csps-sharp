using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Diagnostics;

namespace CSPS.Handler
{
    public class EndWorldBossAttack : GenericHandler<EndWorldBossAttackRequest, EndWorldBossAttackResponse>
    {
        public override async Task<AbstractResponse<EndWorldBossAttackResponse>> HandleRequest(AbstractRequest<EndWorldBossAttackRequest> request, AbstractDataProvider provider)
        {
            var season = await WorldBossManager.GetAttackSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no active world boss attack season."
                };
            }

            if (!CSVManager.DungeonStages.ContainsKey(request.Data.Params.StageID))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Server is missing game data for stage {request.Data.Params.StageID}."
                };
            }

            // check character ownership
            var playerCharacters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);
            if (request.Data.Params.CharUidList.Any(x => !playerCharacters.Exists(y => y.UID == x)))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Current player does not own characters used in dungeon."
                };
            }

            // apply damage
            await WorldBossManager.AddPlayerTurnDamage(request.Token.User_Id, season.Id, request.Data.Params.TurnDamage, provider);
            await WorldBossManager.AddPlayerParticipation(request.Token.User_Id, season.Id, provider);

            var playerData = await WorldBossManager.GetSeasonAttackRecord(request.Token.User_Id, season.Id, provider);
            if (playerData == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Missing player data for attack season."
                };
            }
            var playerRank = await WorldBossManager.GetSeasonAttackRank(request.Token.User_Id, season.Id, provider);
            if (playerRank == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Missing player data for attack season."
                };
            }

            var result = new EndWorldBossAttackResponse()
            {
                DungeonEnterLimitLogObj = null,
                RewardItemList = new(),
                DamageRank = await WorldBossManager.GetNearbyAttackRank(season.Id, playerRank.Rank - 5, playerRank.Rank + 5, provider),
                Damage = playerData.TotalDamage,
                LastDamage = request.Data.Params.Damage
            };

            var playerDetails = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var dungeonDetails = await DungeonManager.GetStageProgressInfo(request.Data.Params.DungeonUniqueKey, provider);
            var clearDetails = await DungeonManager.GetStageClearInfoByUserID(request.Token.User_Id, dungeonDetails.StageID, provider);
            // check this dungeon exists and is not ended.
            if (dungeonDetails.DungeonUniqueKey != request.Data.Params.DungeonUniqueKey || dungeonDetails.EndTime != 0 || dungeonDetails.StageID != request.Data.Params.StageID || clearDetails == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Current dungeon run does not exist or was already completed."
                };
            }

            var stageDetails = CSVManager.DungeonStages[dungeonDetails.StageID];
            var chapterDetails = CSVManager.DungeonChapters[stageDetails.chapterId];
            var clearMissions = CSVManager.DungeonClearMissions.Where(x => x.id == stageDetails.clearMissionId);
            var rankMissions = CSVManager.DungeonRankMissions.Where(x => x.id == stageDetails.rankMissionId);

            var totalLuck = await CSPSUtil.GetLuckBonus(request.Token.User_Id, provider);

            // determine join reward
            var attackBossData = CSVManager.WorldBossAttack.FirstOrDefault(x => x.attackBossID == season.BossId);
            // first clear reward
            if (attackBossData != null)
            {
                // grant first clear bonus
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == attackBossData.joinReward).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData != null)
                        result.RewardItemList.Add(new()
                        {
                            RewardId = 0,
                            ItemType = nextReward.type,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        });
                }
            }

            var turnCount = Math.Min(request.Data.Params.StageTurnCount + 1, clearDetails.BestTurnCount);
            if (clearDetails.BestTurnCount == 0) turnCount = request.Data.Params.StageTurnCount;

            var timestamp = CSPSUtil.GetShortTimestamp();
            var clearTime = timestamp - dungeonDetails.StartTime;
            var bestClearTime = Math.Min(clearTime, clearDetails.BestClearTime);
            if (clearDetails.BestClearTime == 0) bestClearTime = clearTime;

            await DungeonManager.CompleteDungeon(request.Data.Params.DungeonUniqueKey, turnCount, 1, (int)bestClearTime, provider);

            var dungeonLimits = await DungeonManager.GetDungeonLimitsByUserID(request.Token.User_Id, provider);
            if (dungeonLimits.Any(x => x.LimitID == chapterDetails.limitId))
            {
                var limit = dungeonLimits.First(x => x.LimitID == chapterDetails.limitId);
                result.DungeonEnterLimitLogObj = DungeonEnterLimitLogObj.FromInfo(limit);
            }

            var banList = await WorldBossManager.GetBanList(season.Id, provider);
            result.BanInfoList = banList.Select(x => new WorldBossBanInfoObj()
            {
                CharGroup = CSVManager.Characters[x.BanID].groupId,
                AttackRangeID = CSVManager.Characters[x.BanID].attackRange
            }).ToList();

            result.GoodsBuyInfo = new()
            {
                Count = 0,
                Price = 1
            };

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_STAGE, conditionType: request.Data.Params.StageID, includeEmptyType: true
            );

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_CHAPTER_TYPE, conditionType: chapterDetails.type
            );

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}