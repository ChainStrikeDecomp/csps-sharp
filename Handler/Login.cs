using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;

namespace CSPS.Handler
{
    public class Login
    {
        public static AbstractResponse<LoginResponse> HandleRequest(AbstractRequest<LoginRequest> request, AbstractDataProvider provider)
        {
            // handle authentication/token-exchange
            var gameToken = ChainStrike.Instance.DoAuthExchange(request.Data.Params.AccessToken);

            // this new game token will be sent back to the client.

            return new();
        }
    }
}