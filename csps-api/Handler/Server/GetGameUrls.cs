using CSPS.Data;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetGameUrls : GenericHandler<GetGameUrlsRequest, GetGameUrlsResponse>
    {
        public override async Task<AbstractResponse<GetGameUrlsResponse>> HandleRequest(AbstractRequest<GetGameUrlsRequest> request, AbstractDataProvider provider)
        {
            var config = await provider.ExecuteQuery<ServerConfigItem>("SELECT * FROM server_config;");

            if (config.Count == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Server is missing URL configuration."
                };
            }

            var result = new GetGameUrlsResponse();
            foreach (var item in config)
            {
                switch(item.ConfigName)
                {
                    case "auth_url":
                        result.AuthURL = item.ConfigValue;
                        break;
                    case "promotion_url":
                        result.PromotionURL = item.ConfigValue;
                        break;
                    case "service_url":
                        result.ServiceURL = item.ConfigValue;
                        break;
                    case "cdn_url":
                        result.CdnURL = item.ConfigValue;
                        break;
                    case "report_url":
                        result.ReportURL = item.ConfigValue;
                        break;
                    case "chat_web_url":
                        result.ChatWebURL = item.ConfigValue;
                        break;
                }
            }

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = result
            };
        }
    }
}