using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;

namespace CSPS.Handler
{
    public class CheckPatch
    {
        public static CheckPatchResponse HandleRequest(CheckPatchRequest request, AbstractDataProvider provider)
        {
            var patch = provider.ExecuteQuery<ServerPatch>("SELECT * FROM server_patch WHERE id IN (SELECT MAX(id) FROM server_patch);");

            if (patch.Count == 0)
            {
                return new()
                {
                    ErrorCode = 1
                };
            }

            var patchDetails = patch[0];

            return new()
            {
                PatchVersion = patchDetails.patch_version,
                CdnUrl = patchDetails.cdn_url
            };
        }
    }
}