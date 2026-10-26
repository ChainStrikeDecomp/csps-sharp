using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CronusDungeonStart : GenericHandler<CronusDungeonStartRequest, CronusDungeonStartResponse>
    {
        public override async Task<AbstractResponse<CronusDungeonStartResponse>> HandleRequest(AbstractRequest<CronusDungeonStartRequest> request, AbstractDataProvider provider)
        {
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
            var bestFloor = (cronusProgress?.BestFloor ?? 0) + 1;
            if (cronusStage.floor > bestFloor)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"You cannot access this floor (your current floor: {bestFloor})."
                };
            }

            // remove tickets to enter the dungeon.
            var stageDetails = CSVManager.DungeonStages[request.Data.Params.StageId];
            var chapterDetails = CSVManager.DungeonChapters[stageDetails.chapterId];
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

            var result = new CronusDungeonStartResponse()
            {
                DungeonStageInfo = new()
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
                }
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