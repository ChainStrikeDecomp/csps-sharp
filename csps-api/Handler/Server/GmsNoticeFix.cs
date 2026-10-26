using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Linq;

namespace CSPS.Handler
{
    public class GmsNoticeFix : GenericHandler<GmsNoticeFixRequest, GmsNoticeFixResponse>
    {
        public override async Task<AbstractResponse<GmsNoticeFixResponse>> HandleRequest(AbstractRequest<GmsNoticeFixRequest> request, AbstractDataProvider provider)
        {
            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    GmsNoticeDisplay = null,
                    GmsNoticeFix = null
                }
            };
        }
    }
}