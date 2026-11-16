using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CronusHiddenDungeonEnd : GenericHandler<CronusHiddenDungeonEndRequest, CronusHiddenDungeonEndResponse>
    {
        public override async Task<AbstractResponse<CronusHiddenDungeonEndResponse>> HandleRequest(AbstractRequest<CronusHiddenDungeonEndRequest> request, AbstractDataProvider provider)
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

            var result = new CronusHiddenDungeonEndResponse()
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

            var stageProgress = (await CronusManager.GetHiddenStageProgress(request.Token.User_Id, cronusSeason.ID, provider)).FirstOrDefault(x => x.StageID == request.Data.Params.StageId);
            if (stageProgress == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Player has not unlocked this hidden stage yet."
                };
            }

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

            // update dead characters
            foreach (var character in request.Data.Params.DieCharUidList)
            {
                await CharacterManager.SetDiedInCronus(character, cronusStage.grade, provider);
            }

            // grant exp to characters which participated, based on win or lose
            var boosted = (await UserManager.GetActiveBoosts(request.Token.User_Id, provider)).Any(x => x.BoostType == 1);
            var characterExpGain = stageDetails.winCharacterExp;
            characterExpGain = characterExpGain / request.Data.Params.CharUidList.Count;
            foreach (var uid in request.Data.Params.CharUidList)
            {
                var character = await CSPSUtil.GrantCharacterExperience(uid, characterExpGain, boosted, provider);
                result.StageCharList.Add(character);
            }

            var totalLuck = await CSPSUtil.GetLuckBonus(request.Token.User_Id, provider);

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

            // rank can be 1 since it's waves.
            result.DungeonClearRank = 1;

            // grant user exp
            var userExpGain = stageDetails.winUserExp;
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

            // grant any additional rewards
            result.AdditionalRewardList = new List<RewardItem>();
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

            // wave rewards for cronus hidden stages.
            var waveClearCount = Math.Clamp(request.Data.Params.Wave - stageProgress.MaxWave, 0, 15);
            if (waveClearCount > 0)
            {
                var waveRewards = CSVManager.WaveRewards[(stageDetails.waveId, waveClearCount)];
                if (waveRewards.firstReward != 0 && waveClearCount > 0)
                {
                    var rewardDetail = CSVManager.Rewards.Where(x => x.id == waveRewards.firstReward).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var tempReward = new RewardData()
                        {
                            id = nextReward.id,
                            output = nextReward.output,
                            type = nextReward.type,
                            value = (int)Math.Floor(nextReward.value * waveClearCount * totalLuck),
                            weight = nextReward.weight
                        };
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
                            ItemType = tempReward.type,
                            ItemId = 0,
                            ItemIndex = -1,
                            RewardItemObjList = rewardData
                        });
                    }
                }
                if (waveRewards.secondReward != 0 && waveClearCount > 0)
                {
                    var rewardDetail = CSVManager.Rewards.Where(x => x.id == waveRewards.secondReward).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var tempReward = new RewardData()
                        {
                            id = nextReward.id,
                            output = nextReward.output,
                            type = nextReward.type,
                            value = (int)Math.Floor(nextReward.value * waveClearCount * totalLuck),
                            weight = nextReward.weight
                        };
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
                            ItemType = tempReward.type,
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
            // quest update
            if (stageProgress.MaxWave == 0)
            {
                await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_SECRET_ROOM, includeEmptyType: true
                );
            }

            // update cronus hidden stage best waves
            if (stageProgress.MaxWave < request.Data.Params.Wave)
            {
                await CronusManager.UpdateHiddenStageWaveCount(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, cronusStage.id, request.Data.Params.Wave, provider);
            }

            var currentProgress = await CronusManager.GetProgress(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, provider);
            var previousProgress = await CronusManager.GetProgress(request.Token.User_Id, cronusSeason.ID - 1, cronusStage.grade, provider);
            var bestProgress = await CronusManager.GetBestProgress(request.Token.User_Id, cronusStage.grade, provider);

            result.CronusRecord = CronusRecordObj.FromInfo(currentProgress, previousProgress, cronusStage.grade, bestProgress?.BestFloor ?? 0);

            // achievements
            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_STAGE, conditionType: request.Data.Params.StageId, includeEmptyType: true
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