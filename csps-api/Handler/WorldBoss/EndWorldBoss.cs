using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class EndWorldBoss : GenericHandler<EndWorldBossRequest, EndWorldBossResponse>
    {
        public override async Task<AbstractResponse<EndWorldBossResponse>> HandleRequest(AbstractRequest<EndWorldBossRequest> request, AbstractDataProvider provider)
        {
            var season = await WorldBossManager.GetMainSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no active world boss season."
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

            // get the previous stats for this boss, so we can figure out first clear rewards.
            var bossID = request.Data.Params.StageID;
            var previousDamage = await WorldBossManager.GetSeasonBossRecord(request.Token.User_Id, season.ID, bossID, provider);

            // get the open day
            var openDay = (int)Math.Ceiling((CSPSUtil.GetShortTimestamp() - season.StartTime) / (double)TimeSpan.SecondsPerDay);

            // apply damage to the seasonal damage total
            var bossDamage = await WorldBossManager.AddSeasonBossDamage(request.Token.User_Id, season.ID, bossID, request.Data.Params.Damage, provider);

            var seasonStats = await WorldBossManager.GetSeasonBossRank(request.Token.User_Id, season.ID, bossID, provider);

            var result = new EndWorldBossResponse()
            {
                DungeonEnterLimitLogObj = null,
                RewardItemList = new(),
                DamageRank = new()
                {
                    new()
                    {
                        Damage = bossDamage.BestDamage,
                        Rank = seasonStats?.Rank ?? 9999,
                        Nickname = ""
                    }
                },
                OpenDay = openDay,
                SeasonDamage = bossDamage.TotalDamage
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

            // determine grade
            var bossGrade = CSVManager.WorldBossGrades.Where(x => x.score < bossDamage.TotalDamage).OrderByDescending(x => x.score).First();
            // first clear reward
            if (previousDamage == null || previousDamage.TotalDamage < bossGrade.score)
            {
                // grant first clear bonus
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == bossGrade.firstReward).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData != null)
                        result.RewardItemList.Add(new()
                        {
                            RewardId = 0,
                            ItemType = ItemConstants.GOODS_ELYON,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        });
                }
            }

            // participation reward
            if (bossGrade != null)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == bossGrade.bossReward).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData != null)
                        result.RewardItemList.Add(new()
                        {
                            RewardId = 0,
                            ItemType = ItemConstants.GOODS_ELYON,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        });
                }
            }

            // grant the base gold amount
            var goldReward = stageDetails.winGold;
            result.RewardItemList.Add(new()
            {
                RewardId = 0,
                ItemType = ItemConstants.GOODS_GOLD,
                ItemId = 0,
                ItemIndex = -1,
                RewardItemObjList = new()
                {
                    new RewardItem.Object()
                    {
                        ItemId = 0,
                        Count = (int)Math.Floor(goldReward * totalLuck)
                    }
                }
            });
            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_GOLD, (int)Math.Floor(goldReward * totalLuck), provider);

            // grant moonstones/tickets based on win and random chance
            if (stageDetails.winMoonstones != 0)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == stageDetails.winMoonstones).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData != null)
                        result.RewardItemList.Add(new()
                        {
                            RewardId = 0,
                            ItemType = ItemConstants.GOODS_ELYON,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        });
                }
            }

            if (stageDetails.winTickets != 0)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == stageDetails.winTickets).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData != null)
                        result.RewardItemList.Add(new()
                        {
                            RewardId = 0,
                            ItemType = stageDetails.ticketType,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        });
                }
            }

            // grant any additional rewards
            if (stageDetails.additionalReward1 != 0)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == stageDetails.additionalReward1).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData == null)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = "Not enough character or equipment slots to receive dungeon rewards."
                        };
                    }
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
            if (stageDetails.additionalReward2 != 0)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == stageDetails.additionalReward2).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData == null)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = "Not enough character or equipment slots to receive dungeon rewards."
                        };
                    }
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
            if (stageDetails.additionalReward3 != 0)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == stageDetails.additionalReward3).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData == null)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = "Not enough character or equipment slots to receive dungeon rewards."
                        };
                    }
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

            // event goods
            var userGoods = await ItemManager.GetGoodsByUserID(request.Token.User_Id, provider);
            if (userGoods.EventGoodsType != 0)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == GameConstants.EVENT_GOODS_REWARD_ID).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var tempReward = nextReward.WithLuck(totalLuck);
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (rewardData == null)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = "Not enough character or equipment slots to receive dungeon rewards."
                        };
                    }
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

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_STAGE, conditionType: request.Data.Params.StageID, includeEmptyType: true
            );

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_CHAPTER_TYPE, conditionType: chapterDetails.type
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}