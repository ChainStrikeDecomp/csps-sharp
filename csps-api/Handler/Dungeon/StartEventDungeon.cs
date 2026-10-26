using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class StartEventDungeon : GenericHandler<StartEventDungeonRequest, StartEventDungeonResponse>
    {
        public override async Task<AbstractResponse<StartEventDungeonResponse>> HandleRequest(AbstractRequest<StartEventDungeonRequest> request, AbstractDataProvider provider)
        {
            var result = new StartEventDungeonResponse();

            if (!CSVManager.DungeonStages.ContainsKey(request.Data.Params.StageId))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"The server does not contain data for a dungeon with ID {request.Data.Params.StageId}."
                };
            }

            // check character ownership
            var playerCharacters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);
            if (request.Data.Params.CharUidList.Any(x => !playerCharacters.Exists(y => y.UID == x)))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Current player does not own characters selected for dungeon."
                };
            }

            
            var stageDetails = CSVManager.DungeonStages[request.Data.Params.StageId];
            var chapterDetails = CSVManager.DungeonChapters[stageDetails.chapterId];

            // check day of week
            var schedule = CSVManager.SeasonalSchedules.FirstOrDefault(x => x.id == chapterDetails.seasonalSchedule && x.startDay == DateTime.Now.DayOfWeek);
            if (schedule == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"The requested dungeon is not open."
                };
            }

            // check entry limits
            var dungeonLimit = await DungeonManager.GetDungeonLimit(request.Token.User_Id, chapterDetails.limitId, provider);
            if (dungeonLimit != null)
            {
                var limitDetail = CSVManager.DungeonLimits.FirstOrDefault(x => x.id == chapterDetails.limitId && x.purchaseCount == dungeonLimit.PurchaseCount);
                if (limitDetail == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_RESTART,
                        ErrorMessage = $"The requested dungeon does not have entry limits and is likely not an event dungeon."
                    };
                }

                if (dungeonLimit.EntryCount >= limitDetail.entries)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_RESTART,
                        ErrorMessage = $"All entries for the requested dungeon have been used up ({dungeonLimit.EntryCount} / {limitDetail.entries})."
                    };
                }
            }

            // consume dungeon entry
            await DungeonManager.UpdateDungeonLimitEntryCount(request.Token.User_Id, chapterDetails.limitId, provider);

            // remove tickets to enter the dungeon.
            var ticketCount = await ItemManager.GetGoodsCountByType(request.Token.User_Id, stageDetails.ticketType, provider);

            if (ticketCount < stageDetails.ticketValue)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not have enough tickets to access this dungeon ({ticketCount} / {stageDetails.ticketValue})."
                };
            }
            await ItemManager.UpdateGoods(request.Token.User_Id, stageDetails.ticketType, -stageDetails.ticketValue, provider);

            // get the best clear stats for this dungeon.
            var clearDetails = await DungeonManager.CreateNewDungeonAttempt(request.Token.User_Id, request.Data.Params.StageId, false, provider);
            var progressDetails = await DungeonManager.GetStageProgressInfo(clearDetails.DungeonUniqueKey, provider);

            result.DungeonStageInfo = new()
            {
                DungeonUniqueKey = clearDetails.DungeonUniqueKey,
                ChapterId = stageDetails.chapterId,
                StageId = request.Data.Params.StageId,
                StageGrade = chapterDetails.grade,
                BestTurnCount = clearDetails.BestTurnCount,
                ClearRank = clearDetails.ClearRank,
                BestClearTime = clearDetails.BestClearTime,
                StartTime = (int)progressDetails.StartTime,
                EndTime = (int)progressDetails.EndTime
            };

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_ENTER_STAGE, conditionType: request.Data.Params.StageId
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}