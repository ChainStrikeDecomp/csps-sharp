using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Reflection;

namespace CSPS.Handler
{
    public class CronusDungeonEnd : GenericHandler<CronusDungeonEndRequest, CronusDungeonEndResponse>
    {
        public override async Task<AbstractResponse<CronusDungeonEndResponse>> HandleRequest(AbstractRequest<CronusDungeonEndRequest> request, AbstractDataProvider provider)
        {
            if (!CSVManager.DungeonStages.ContainsKey(request.Data.Params.StageId))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Server is missing game data for stage {request.Data.Params.StageId}."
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

            if (request.Data.Params.DieCharUidList.Any(x => !playerCharacters.Exists(y => y.UID == x)))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Current player does not own characters used in dungeon."
                };
            }

            var result = new CronusDungeonEndResponse()
            {
                GmsHotTimeEventList = new(),
                DungeonClearRank = 0,
                DungeonStageInfo = null,
                StageCharList = new(),
                EventGoodsType = 0,
                AdditionalRewardList = new(),
                sRankRewardItem = null,
                FirstClearReward = null,
                DailyMissionRewardList = new(),
                RewardItemList = new(),
                UserExp = 0,
                UserLevel = 0
            };

            // check Cronus progress
            var cronusStage = CSVManager.CronusStages.FirstOrDefault(x => x.id == request.Data.Params.StageId);
            if (cronusStage == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Stage with ID {request.Data.Params.StageId} is not a Forgotten Tower stage."
                };
            }

            var cronusSeason = await CronusManager.GetCurrentSeason(provider);
            if (cronusSeason == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"No Forgotten Tower season exists."
                };
            }

            var cronusProgress = await CronusManager.GetProgress(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, provider);
            var bestFloor = cronusProgress?.BestFloor ?? 0;

            var playerDetails = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var dungeonDetails = await DungeonManager.GetStageProgressInfo(request.Data.Params.DungeonUniqueKey, provider);
            var clearDetails = await DungeonManager.GetStageClearInfoByUserID(request.Token.User_Id, dungeonDetails.StageID, provider);
            // check this dungeon exists and is not ended.
            if (dungeonDetails.DungeonUniqueKey != request.Data.Params.DungeonUniqueKey || dungeonDetails.EndTime != 0 || dungeonDetails.StageID != request.Data.Params.StageId || clearDetails == null)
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

            // check if the stage was a) cleared, and b) s-ranked
            var isWin = clearMissions.All(x => request.Data.Params.ClearMissionList.Contains(x.clearType));
            var isSRank = rankMissions.All(x => request.Data.Params.RankMissionList.Contains(x.type));

            // update dead characters
            foreach (var character in request.Data.Params.DieCharUidList)
            {
                await CharacterManager.SetDiedInCronus(character, cronusStage.grade, provider);
            }

            // grant exp to characters which participated, based on win or lose
            var boosted = (await UserManager.GetActiveBoosts(request.Token.User_Id, provider)).Any(x => x.BoostType == 1);
            var characterExpGain = isWin ? stageDetails.winCharacterExp : stageDetails.loseCharacterExp;
            characterExpGain = characterExpGain / request.Data.Params.CharUidList.Count;
            foreach (var uid in request.Data.Params.CharUidList)
            {
                var character = await CSPSUtil.GrantCharacterExperience(uid, characterExpGain, boosted, provider);
                result.StageCharList.Add(character);
            }

            var totalLuck = await CSPSUtil.GetLuckBonus(request.Token.User_Id, provider);

            // grant the base gold amount
            var goldReward = isWin ? stageDetails.winGold : stageDetails.loseGold;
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
            if (isWin && stageDetails.winMoonstones != 0)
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

            if (isWin && stageDetails.winTickets != 0)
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

            // check if s-rank reward has been granted previously. if not, grant it now.
            if (isWin && isSRank && clearDetails.ClearRank < 3 && stageDetails.sRankReward != 0)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == stageDetails.sRankReward).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                    if (rewardData != null)
                        result.sRankRewardItem = new()
                        {
                            RewardId = 0,
                            ItemType = nextReward.type,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        };
                }
            }

            // calculate rank based on missions cleared
            if (isSRank && isWin)
            {
                result.DungeonClearRank = 3;
            }
            else if (isWin)
            {
                result.DungeonClearRank = 1;
                if (request.Data.Params.RankMissionList.Count > 0)
                {
                    result.DungeonClearRank = 2;
                }
            }
            else
            {
                result.DungeonClearRank = 0;
            }

            // grant user exp
            var userExpGain = isWin ? stageDetails.winUserExp : stageDetails.loseUserExp;
            var userExperienceDetails = CSVManager.UserLevels[playerDetails.Level];

            // increase the character's level each time they reach an exp threshold.
            playerDetails.Exp += userExpGain;
            while (playerDetails.Exp >= userExperienceDetails.nextLevelExp)
            {
                // check if the level is maxed for the current grade.
                if (userExperienceDetails.nextLevelExp == 0)
                {
                    playerDetails.Exp = 0;
                    break;
                }

                // increase level, remove required exp
                playerDetails.Exp -= userExperienceDetails.nextLevelExp;
                playerDetails.Level += 1;

                await QuestManager.SetQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_USER_LEVEL, conditionType: playerDetails.Level
                );

                userExperienceDetails = CSVManager.UserLevels[playerDetails.Level];
                await UserManager.AddTickets(request.Token.User_Id, userExperienceDetails.maxPveTickets, userExperienceDetails.maxPvpTickets, provider);
            }

            // update
            await UserManager.SetExperience(request.Token.User_Id, playerDetails.Level, playerDetails.Exp, provider);

            result.UserLevel = playerDetails.Level;
            result.UserExp = playerDetails.Exp;

            if (bestFloor < cronusStage.floor)
            {
                // grant any additional rewards
                result.AdditionalRewardList = new List<RewardItem>();
                if (isWin && stageDetails.additionalReward1 != 0)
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
                        result.AdditionalRewardList.Add(new()
                        {
                            RewardId = 0,
                            ItemType = nextReward.type,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        });
                    }
                }
                if (isWin && stageDetails.additionalReward2 != 0)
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
                        result.AdditionalRewardList.Add(new()
                        {
                            RewardId = 0,
                            ItemType = nextReward.type,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        });
                    }
                }
                if (isWin && stageDetails.additionalReward3 != 0)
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
                        result.AdditionalRewardList.Add(new()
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

            // event goods - TODO
            var turnCount = Math.Min(request.Data.Params.StageTurnCount + 1, clearDetails.BestTurnCount);
            if (clearDetails.BestTurnCount == 0) turnCount = request.Data.Params.StageTurnCount;

            var timestamp = CSPSUtil.GetShortTimestamp();
            var clearTime = timestamp - dungeonDetails.StartTime;
            var bestClearTime = Math.Min(clearTime, clearDetails.BestClearTime);
            if (clearDetails.BestClearTime == 0) bestClearTime = clearTime;

            await DungeonManager.CompleteDungeon(request.Data.Params.DungeonUniqueKey, turnCount, Math.Max(result.DungeonClearRank, clearDetails.ClearRank), (int)bestClearTime, provider);
            if (result.DungeonClearRank == GameConstants.STAGE_RANK_S && result.DungeonClearRank > clearDetails.ClearRank)
            {
                await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_RANK_S, conditionType: 1, includeEmptyType: true
                );
            }

            // refetch clear and progress details
            dungeonDetails = await DungeonManager.GetStageProgressInfo(request.Data.Params.DungeonUniqueKey, provider);
            clearDetails = await DungeonManager.GetStageClearInfoByUserID(request.Token.User_Id, dungeonDetails.StageID, provider);

            var serverEventsList = await ServiceManager.GetHotTimeEvents(provider);
            foreach (var timedEvent in serverEventsList)
            {
                result.GmsHotTimeEventList.Add(new()
                {
                    Idx = timedEvent.Id,
                    DungeonChapterType = timedEvent.ChapterType,
                    EventType = timedEvent.EventType,
                    StartTime = timedEvent.StartTime,
                    EndTime = timedEvent.EndTime
                });
            }

            result.DungeonStageInfo = new()
            {
                DungeonUniqueKey = dungeonDetails.DungeonUniqueKey,
                ChapterId = stageDetails.chapterId,
                StageId = stageDetails.id,
                StageGrade = chapterDetails.grade,
                BestTurnCount = clearDetails.BestTurnCount,
                ClearRank = clearDetails.ClearRank,
                BestClearTime = clearDetails.BestClearTime,
                StartTime = (int)dungeonDetails.StartTime,
                EndTime = (int)dungeonDetails.EndTime
            };

            // cronus-specific:
            // 6. update cronus credit (if unlocked a new hidden stage)
            if (isWin && bestFloor < cronusStage.floor)
            {
                // grant reward item
                if (cronusStage.firstClearReward != 0)
                {
                    var rewardDetail = CSVManager.Rewards.Where(x => x.id == cronusStage.firstClearReward).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                        if (rewardData != null)
                            result.OnceRewardItem = new()
                            {
                                RewardId = 0,
                                ItemType = nextReward.type,
                                ItemId = 0,
                                ItemIndex = -1,
                                RewardItemObjList = rewardData
                            };
                    }
                }

                // update character tracking
                foreach(var character in result.StageCharList)
                {
                    await CronusManager.AddCronusCharacterTracking(request.Token.User_Id, cronusSeason.ID, request.Data.Params.StageId, character.ID, provider);
                }

                bestFloor = Math.Max(bestFloor, cronusStage.floor);
                await CronusManager.UpdateProgress(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, bestFloor, provider);
            }

            // add any hidden stage unlock tracking
            if (isSRank)
            {
                var hiddenUnlocks = await CronusManager.GetHiddenStageUnlocks(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, provider);
                var targetTracking = CSVManager.CronusStages.Where(x => x.hidden && x.hiddenStages.Contains(request.Data.Params.StageId));
                foreach (var target in targetTracking)
                {
                    if (!hiddenUnlocks.Any(x => x.StageID == target.id && x.UnlockID == request.Data.Params.StageId))
                    {
                        await CronusManager.SetHiddenStageUnlock(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, target.id, request.Data.Params.StageId, provider);
                    }
                }

                // refresh unlocks
                var hiddenStages = await CronusManager.GetHiddenStageProgress(request.Token.User_Id, cronusSeason.ID, provider);
                hiddenUnlocks = await CronusManager.GetHiddenStageUnlocks(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, provider);
                foreach (var target in targetTracking)
                {
                    if (!hiddenStages.Any(x => x.StageID == target.id) && target.hiddenStages.All(x => hiddenUnlocks.Any(y => y.UnlockID == x))) 
                    {
                        await CronusManager.UnlockHiddenStage(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, target.id, provider);
                        result.CronusHiddenStage = CronusHiddenStageObj.FromInfo(await CronusManager.GetHiddenStageProgress(request.Token.User_Id, cronusSeason.ID, target.id, cronusStage.grade, provider));
                    }
                }
            }

            if (isWin)
            {
                // quest update
                await QuestManager.SetQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_CRONOUS, conditionType: cronusStage.floor
                );
            }

            var currentProgress = await CronusManager.GetProgress(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, provider);
            var previousProgress = await CronusManager.GetProgress(request.Token.User_Id, cronusSeason.ID - 1, cronusStage.grade, provider);
            result.CronusRecord = CronusRecordObj.FromInfo(currentProgress, previousProgress, cronusStage.grade, bestFloor);

            // achievements
            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_STAGE, conditionType: request.Data.Params.StageId, includeEmptyType: true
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