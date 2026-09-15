using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Linq;

namespace CSPS.Handler
{
    public class GetChatServerInfo : GenericHandler<GetChatServerInfoRequest, GetChatServerInfoResponse>
    {
        public override AbstractResponse<GetChatServerInfoResponse> HandleRequest(AbstractRequest<GetChatServerInfoRequest> request, AbstractDataProvider provider)
        {
            var playerDetails = UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var serverDetails = ServiceManager.GetChatServerInfo("chainstrike", provider);
            var chatServerToken = ServiceManager.GetChatToken(request.Token, playerDetails);

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    ServerIP = serverDetails.ChatServerIP,
                    ServerPort = serverDetails.ChatServerPort,
                    ServerDNS = serverDetails.ChatServerURL,
                    LoginKey = chatServerToken,
                    GameServerID = 1019,
                    GameServerName = "chainstrike",
                    Result = 100,
                    RemainSec = 300,
                    Message = ""
                }
            };
        }
    }
}