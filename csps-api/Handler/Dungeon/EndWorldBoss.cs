using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class EndWorldBoss : GenericHandler<EndWorldBossRequest, EndWorldBossResponse>
    {
        public override async Task<AbstractResponse<EndWorldBossResponse>> HandleRequest(AbstractRequest<EndWorldBossRequest> request, AbstractDataProvider provider)
        {
            var result = new EndWorldBossResponse();

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}