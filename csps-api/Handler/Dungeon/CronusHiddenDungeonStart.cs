using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CronusHiddenDungeonStart : GenericHandler<CronusHiddenDungeonStartRequest, CronusHiddenDungeonStartResponse>
    {
        public override async Task<AbstractResponse<CronusHiddenDungeonStartResponse>> HandleRequest(AbstractRequest<CronusHiddenDungeonStartRequest> request, AbstractDataProvider provider)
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

            var stageProgress = (await CronusManager.GetHiddenStageProgress(request.Token.User_Id, cronusSeason.ID, provider)).FirstOrDefault(x => x.StageID == request.Data.Params.StageId);
            if (stageProgress == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Player has not unlocked this hidden stage yet."
                };
            }

            if (stageProgress.Entries <= 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Player has no entries remaining for this stage."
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

            // subtract entry
            await CronusManager.ClaimHiddenStageEntry(request.Token.User_Id, cronusSeason.ID, cronusStage.grade, request.Data.Params.StageId, provider);

            // get the best clear stats for this dungeon.
            var clearDetails = await DungeonManager.CreateNewDungeonAttempt(request.Token.User_Id, request.Data.Params.StageId, false, provider);

            var result = new CronusHiddenDungeonStartResponse()
            {
                DungeonUniqueKey = clearDetails.DungeonUniqueKey
            };

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_ENTER_STAGE, conditionType: request.Data.Params.StageId
            );

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}