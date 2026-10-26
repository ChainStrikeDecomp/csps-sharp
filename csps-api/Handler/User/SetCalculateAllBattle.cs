using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCalculateAllBattle : GenericHandler<SetCalculateAllBattleRequest, SetCalculateAllBattleResponse>
    {
        public override async Task<AbstractResponse<SetCalculateAllBattleResponse>> HandleRequest(AbstractRequest<SetCalculateAllBattleRequest> request, AbstractDataProvider provider)
        {
            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
            };
        }
    }
}