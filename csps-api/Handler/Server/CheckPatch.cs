using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CheckPatch : GenericHandler<CheckPatchRequest, CheckPatchResponse>
    {
        public override AbstractResponse<CheckPatchResponse> HandleRequest(AbstractRequest<CheckPatchRequest> request, AbstractDataProvider provider)
        {
            var patch = provider.ExecuteQuery<ServerPatch>("SELECT * FROM server_patch WHERE id IN (SELECT MAX(id) FROM server_patch);");

            if (patch.Count == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Server is missing patch details."
                };
            }

            var patchDetails = patch[0];

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = new()
                {
                    PatchVersion = patchDetails.PatchVersion,
                    CdnUrl = patchDetails.CdnUrl
                }
            };
        }
    }
}