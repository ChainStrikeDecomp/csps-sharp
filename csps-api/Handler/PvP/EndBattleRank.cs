using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class EndBattleRank : GenericHandler<EndBattleRankRequest, EndBattleRankResponse>
    {
        public override async Task<AbstractResponse<EndBattleRankResponse>> HandleRequest(AbstractRequest<EndBattleRankRequest> request, AbstractDataProvider provider)
        {
            var result = new EndBattleRankResponse();

            var season = (await BattleManager.GetActiveBattleSeasons(provider)).First(x => x.ID == 2);
            await BattleManager.EnsurePlayerBattleData(request.Token.User_Id, season.Idx, provider);
            await BattleManager.EnsurePlayerBattleData(request.Data.Params.DefenseID, season.Idx, provider);

            // get starting stats
            var offenseStats = await BattleManager.GetBattleRankProgressInfo(request.Token.User_Id, season.Idx, provider);
            if (offenseStats == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "Player PVP stats do not exist."
                };
            }

            var defenseStats = await BattleManager.GetBattleRankProgressInfo(request.Data.Params.DefenseID, season.Idx, provider);
            if (defenseStats == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "Opponent PVP stats do not exist."
                };
            }

            // compute score change for the winner and loser.
            var offenseScoreChange = 0;
            var defenseScoreChange = 0;
            if (request.Data.Params.WinnerID == request.Token.User_Id)
            {
                (offenseScoreChange, defenseScoreChange) = CSPSUtil.CalculateRatingChange(offenseStats.Score, defenseStats.Score);
            }
            else
            {
                (defenseScoreChange, offenseScoreChange) = CSPSUtil.CalculateRatingChange(defenseStats.Score, offenseStats.Score);
            }

            // update scores
            await BattleManager.UpdatePlayerScore(request.Token.User_Id, season.Idx, offenseScoreChange, provider);
            await BattleManager.UpdatePlayerScore(request.Data.Params.DefenseID, season.Idx, defenseScoreChange, provider);

            var offenseWinner = request.Data.Params.WinnerID == request.Token.User_Id;

            // determine honor gain
            var offenseGrade = CSVManager.PvPGrades.FirstOrDefault(x => x.id == PVP_GRADE_TYPE.PVP && x.minScore <= offenseStats.Score && x.maxScore >= offenseStats.Score);
            var defenseGrade = CSVManager.PvPGrades.FirstOrDefault(x => x.id == PVP_GRADE_TYPE.PVP && x.minScore <= defenseStats.Score && x.maxScore >= defenseStats.Score);
            if (offenseGrade == null || defenseGrade == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "PvP grade does not exist for battle members."
                };
            }

            if (offenseWinner)
            {
                await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, defenseGrade.honorPoint, provider);
                await ItemManager.UpdateGoods(request.Data.Params.DefenseID, ItemConstants.GOODS_HONOR_POINT, offenseGrade.losePoint, provider);
            }
            else
            {
                await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, defenseGrade.losePoint, provider);
                await ItemManager.UpdateGoods(request.Data.Params.DefenseID, ItemConstants.GOODS_HONOR_POINT, offenseGrade.honorPoint, provider);
            }

            // determine stats updates
            var offenseStatsChange = new PvPBattleStatsInfo()
            {
                UserID = request.Token.User_Id,
                SeasonID = season.Idx,
                Type = BattleStatsType.ATTACK,
                WinCount = offenseWinner ? 1 : 0,
                LoseCount = offenseWinner ? 0 : 1,
                NexusWins = (offenseWinner && request.Data.Params.IsDefenseNexus != 0) ? 1 : 0,
                // note: doing this based on chars surviving because the game sends 'IsOffenseNexus' wrongly for unknown reasons
                NexusLosses = (!offenseWinner && request.Data.Params.OffenseSurviveChar > 0) ? 1 : 0,
                EnemiesKilled = request.Data.Params.DefenseCharCnt - request.Data.Params.DefenseSurviveChar,
                ArmiesKilled = request.Data.Params.DefenseSurviveChar == 0 ? 1 : 0,
                HonorGained = offenseWinner ? defenseGrade.honorPoint : defenseGrade.losePoint,
                ScoreGained = offenseScoreChange
            };
            await BattleManager.PutUpdatedStats(request.Token.User_Id, season.Idx, offenseStatsChange, provider);

            var defenseStatsChange = new PvPBattleStatsInfo()
            {
                UserID = request.Data.Params.DefenseID,
                SeasonID = season.Idx,
                Type = BattleStatsType.DEFENSE,
                WinCount = offenseWinner ? 0 : 1,
                LoseCount = offenseWinner ? 1 : 0,
                // note: doing this based on chars surviving because the game sends 'IsOffenseNexus' wrongly for unknown reasons
                NexusWins = (!offenseWinner && request.Data.Params.OffenseSurviveChar > 0) ? 1 : 0,
                NexusLosses = (offenseWinner && request.Data.Params.IsDefenseNexus != 0) ? 1 : 0,
                EnemiesKilled = request.Data.Params.OffenseCharCnt - request.Data.Params.OffenseSurviveChar,
                ArmiesKilled = request.Data.Params.OffenseSurviveChar == 0 ? 1 : 0,
                HonorGained = !offenseWinner ? offenseGrade.losePoint : offenseGrade.honorPoint,
                ScoreGained = defenseScoreChange
            };
            await BattleManager.PutUpdatedStats(request.Data.Params.DefenseID, season.Idx, defenseStatsChange, provider);

            // update winstreak
            if (offenseWinner)
                await BattleManager.UpdateWinStreak(request.Token.User_Id, season.Idx, offenseStats.ConsecutiveWins + 1, provider);
            else
                await BattleManager.UpdateWinStreak(request.Token.User_Id, season.Idx, 0, provider);

            // update daily wins
            if (offenseWinner)
                await BattleManager.AddDailyWin(request.Token.User_Id, season.Idx, provider);

            // finalize revenge log
            await BattleManager.UpdateBattleLogWinner(request.Token.User_Id, request.Data.Params.DefenseID, request.Data.Params.WinnerID, season.Idx, defenseStatsChange.HonorGained, provider);

            // re-fetch
            var offenseProgress = await BattleManager.GetBattleRankProgress(request.Token.User_Id, season.Idx, provider);
            var defenseProgress = await BattleManager.GetBattleRankProgress(request.Data.Params.DefenseID, season.Idx, provider);
            result.MyScore = offenseProgress.Score;
            result.BattleUserScore = defenseProgress.Score;
            result.MyRank = offenseProgress.Rank;
            if (offenseWinner)
            {
                result.WinScore = offenseScoreChange;
                result.LoseScore = defenseScoreChange;
            }
            else
            {
                result.WinScore = defenseScoreChange;
                result.LoseScore = offenseScoreChange;
            }
            result.Successive = offenseProgress.ConsecutiveWins;

            result.BattleDailyMissionObj = new()
            {
                BattleWinCount = offenseProgress.DailyWins,
                ResetTime = offenseProgress.WinResetTime,
                RewardID = 0
            };

            if (offenseWinner)
            {
                var dailyWinData = CSVManager.PvPDailyRewards.FirstOrDefault(x => x.grade == offenseGrade.grade && x.count == offenseProgress.DailyWins);
                if (dailyWinData != null)
                {
                    result.BattleDailyRewardList = new();
                    if (dailyWinData.firstReward != 0)
                    {
                        var rewardDetail = CSVManager.Rewards.Where(x => x.id == dailyWinData.firstReward).ToList();
                        var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                        if (nextReward.value != 0)
                        {
                            var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                            if (rewardData == null)
                            {
                                return new()
                                {
                                    ErrorCode = ResultConstants.RESULT_ERROR,
                                    ErrorMessage = "Not enough character or equipment slots to receive dungeon rewards."
                                };
                            }
                            result.BattleDailyRewardList.Add(new()
                            {
                                RewardId = 0,
                                ItemType = nextReward.type,
                                ItemId = 0,
                                ItemIndex = -1,
                                RewardItemObjList = rewardData
                            });

                            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                                conditionMode: QuestConstants.QUEST_CONDITION_CLAIM_DAILY_ARENA_REWARD
                            );
                        }
                    }
                    if (dailyWinData.secondReward != 0)
                    {
                        var rewardDetail = CSVManager.Rewards.Where(x => x.id == dailyWinData.secondReward).ToList();
                        var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                        if (nextReward.value != 0)
                        {
                            var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                            if (rewardData == null)
                            {
                                return new()
                                {
                                    ErrorCode = ResultConstants.RESULT_ERROR,
                                    ErrorMessage = "Not enough character or equipment slots to receive dungeon rewards."
                                };
                            }
                            result.BattleDailyRewardList.Add(new()
                            {
                                RewardId = 0,
                                ItemType = nextReward.type,
                                ItemId = 0,
                                ItemIndex = -1,
                                RewardItemObjList = rewardData
                            });
                        }
                    }
                }
            }

            if (offenseWinner)
            {
                await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_PROMOTION_BATTLE, includeEmptyType: true
                );

                await QuestManager.SetQuestProgressWithType(request.Token.User_Id, result.Successive, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_CONSECUTIVE_PROMOTION_BATTLE_WINS, includeEmptyType: true
                );

                if (offenseStatsChange.NexusWins == 1)
                {
                    await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                        conditionMode: QuestConstants.QUEST_CONDITION_DEFEAT_NEXUS_AND_WIN, includeEmptyType: true
                    );
                }
            }

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, offenseStatsChange.EnemiesKilled, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_DEFEAT_GUARDIAN, includeEmptyType: true
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}