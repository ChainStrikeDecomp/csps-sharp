using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetEventQuestProgress : GenericHandler<GetEventQuestProgressRequest, GetEventQuestProgressResponse>
    {
        public override async Task<AbstractResponse<GetEventQuestProgressResponse>> HandleRequest(AbstractRequest<GetEventQuestProgressRequest> request, AbstractDataProvider provider)
        {
            var result = new GetEventQuestProgressResponse();

            result.EventProgress = await EventManager.GetEventPointProgress(request.Token.User_Id, request.Data.Params.EventID, provider);
            result.QuestProgressList = await EventManager.GetEventQuestProgress(request.Token.User_Id, request.Data.Params.EventID, provider);
            result.EventRewardList = await EventManager.GetEventRewardProgress(request.Token.User_Id, request.Data.Params.EventID, provider);
            result.EventExtraData = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}