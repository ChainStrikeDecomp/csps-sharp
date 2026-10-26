using CSPS.Data;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Linq;

namespace CSPS.Handler
{
    public class GetHiveAuthServer : GenericHandler<GetHiveAuthServerRequest, GetHiveAuthServerResponse>
    {
        public override async Task<AbstractResponse<GetHiveAuthServerResponse>> HandleRequest(AbstractRequest<GetHiveAuthServerRequest> request, AbstractDataProvider provider)
        {
            var serverAuth = await provider.ExecuteQuery<ServerConfigItem>("SELECT * FROM server_config WHERE config_name = 'auth_url';");

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    AuthServer = serverAuth[0].ConfigValue
                }
            };
        }
    }
}