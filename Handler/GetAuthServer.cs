using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Shared;
using UnityEditor.PackageManager;

namespace CSPS.Handler
{
    public class GetAuthServer : GenericHandler<GetAuthServerRequest, GetAuthServerResponse>
    {
        public override AbstractResponse<GetAuthServerResponse> HandleRequest(AbstractRequest<GetAuthServerRequest> request, AbstractDataProvider provider)
        {
            var config = provider.ExecuteQuery<ServerConfigItem>("SELECT * FROM server_config WHERE config_name = 'auth_url';");

            if (config.Count == 0)
            {
                return new()
                {
                    ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.DB_FAILED,
                };
            }

            if (config.Count > 1)
            {
                return new()
                {
                    ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.DB_FAILED,
                };
            }

            var configValue = config[0].ConfigValue;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    AuthURL = configValue
                }
            };
        }
    }
}