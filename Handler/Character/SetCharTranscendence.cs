using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharTranscendence : GenericHandler<SetCharTranscendenceRequest, SetCharTranscendenceResponse>
    {
        public override AbstractResponse<SetCharTranscendenceResponse> HandleRequest(AbstractRequest<SetCharTranscendenceRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharTranscendenceResponse();

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}