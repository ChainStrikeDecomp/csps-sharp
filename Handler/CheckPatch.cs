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
                    ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                };
            }

            var patchDetails = patch[0];

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    PatchVersion = patchDetails.PatchVersion,
                    CdnUrl = patchDetails.CdnUrl
                }
            };
        }
    }
}