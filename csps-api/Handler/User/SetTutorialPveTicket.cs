using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetTutorialPveTicket : GenericHandler<SetTutorialPveTicketRequest, SetTutorialPveTicketResponse>
    {
        public override async Task<AbstractResponse<SetTutorialPveTicketResponse>> HandleRequest(AbstractRequest<SetTutorialPveTicketRequest> request, AbstractDataProvider provider)
        {
            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
            };
        }
    }
}