using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class PrequelSkip : GenericHandler<PrequelSkipRequest, PrequelSkipResponse>
    {
        public override async Task<AbstractResponse<PrequelSkipResponse>> HandleRequest(AbstractRequest<PrequelSkipRequest> request, AbstractDataProvider provider)
        {
            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
            };
        }
    }
}