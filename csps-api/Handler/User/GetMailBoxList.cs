using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetMailBoxList : GenericHandler<GetMailBoxListRequest, GetMailBoxListResponse>
    {
        public override async Task<AbstractResponse<GetMailBoxListResponse>> HandleRequest(AbstractRequest<GetMailBoxListRequest> request, AbstractDataProvider provider)
        {
            var result = new GetMailBoxListResponse();
            result.MailBoxList = await CSPSUtil.GetMailList(request.Token.User_Id, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}