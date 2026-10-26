using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class DungeonContinue : GenericHandler<DungeonContinueRequest, DungeonContinueResponse>
    {
        public override async Task<AbstractResponse<DungeonContinueResponse>> HandleRequest(AbstractRequest<DungeonContinueRequest> request, AbstractDataProvider provider)
        {
            var result = new DungeonContinueResponse();

            if (!CSVManager.DungeonStages.ContainsKey(request.Data.Params.DungeonStageID))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Server is missing game data for stage {request.Data.Params.DungeonStageID}."
                };
            }

            var dungeonDetails = await DungeonManager.GetStageProgressInfo(request.Data.Params.DungeonUniqueKey, provider);
            // check this dungeon exists and is not ended.
            if (dungeonDetails.DungeonUniqueKey != request.Data.Params.DungeonUniqueKey || dungeonDetails.EndTime != 0 || dungeonDetails.StageID != request.Data.Params.DungeonStageID)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Current dungeon run does not exist or was already completed."
                };
            }

            var stageDetails = CSVManager.DungeonStages[dungeonDetails.StageID];
            var chapterDetails = CSVManager.DungeonChapters[stageDetails.chapterId];

            if (dungeonDetails.ContinueCount >= chapterDetails.continueLimit)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You have already used up all your continues for this dungeon."
                };
            }

            var totalMoonstones = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
            if (totalMoonstones < chapterDetails.continuePrice)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Not enough moonstones for dungeon continue ({totalMoonstones} / {chapterDetails.continuePrice})."
                };
            }
            await ItemManager.SubtractTotalElyon(request.Token.User_Id, chapterDetails.continuePrice, provider);

            await DungeonManager.IncreaseDungeonContinueCount(request.Data.Params.DungeonUniqueKey, provider);

            result.DungeonContinueCount = dungeonDetails.ContinueCount + 1;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}