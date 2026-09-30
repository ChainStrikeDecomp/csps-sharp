using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CSPS.Handler
{
    public class ConnectUnity : GenericHandler<ConnectUnityRequest, ConnectUnityResponse>
    {
        public override AbstractResponse<ConnectUnityResponse> HandleRequest(AbstractRequest<ConnectUnityRequest> request, AbstractDataProvider provider)
        {
            var result = new ConnectUnityResponse();

            var jwksText = new HttpClient().GetStringAsync("https://player-auth.services.api.unity.com/.well-known/jwks.json").GetAwaiter().GetResult();
            var jwks = new JsonWebKeySet(jwksText);
            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.FromMinutes(2),
                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = jwks.Keys,
                RequireSignedTokens = true,
                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.RsaSha256
                }
            };

            var token = new JsonWebTokenHandler().ValidateTokenAsync(request.Data.Params.AccessToken, parameters).GetAwaiter().GetResult();
            if (!token.IsValid)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Auth token could not be validated."
                };
            }

            var jwtToken = token.SecurityToken as JsonWebToken;
            string playerId = jwtToken?.Subject ?? "";

            if (string.IsNullOrEmpty(playerId))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Auth token did not contain a player ID."
                };
            }

            // lookup the user ID, or create a new user if needed.
            var hiveUser = UserManager.GetHiveUserByProviderID(playerId, provider);
            if (hiveUser != null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Hive user is already associated with another account."
                };
            }

            UserManager.SetHiveUserProviderID(request.Token.Hive_User, playerId, provider);

            result.ProviderId = $"{AuthConstants.PROVIDER_UNITY}::Provider::{playerId}";
            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}