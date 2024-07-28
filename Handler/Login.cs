using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;

namespace CSPS.Handler
{
    public class Login
    {
        public static LoginResponse HandleRequest(LoginRequest request, AbstractDataProvider provider)
        {
            return new();
        }
    }
}