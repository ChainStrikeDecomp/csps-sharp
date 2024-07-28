using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using UnityEditor.PackageManager;

namespace CSPS.Handler
{
    public class GetAuthServer
    {
        public static GetAuthServerResponse HandleRequest(GetAuthServerRequest request, AbstractDataProvider provider)
        {
            var config = provider.ExecuteQuery<ServerConfigItem>("SELECT * FROM server_config WHERE config_name = 'auth_url';");

            if (config.Count == 0)
            {
                return new()
                {
                    ErrorCode = 1
                };
            }

            if (config.Count > 1)
            {
                return new()
                {
                    ErrorCode = 2
                };
            }

            var configValue = config[0].config_value;

            return new()
            {
                AuthURL = configValue
            };
        }
    }
}