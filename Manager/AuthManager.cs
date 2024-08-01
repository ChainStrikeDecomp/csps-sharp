using CSPS.Data.DBO;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using System;

namespace CSPS.Manager
{
    public class AuthManager
    {
        public static string DoAuthExchange(string authToken, GameUserInfo user)
        {
            switch (ChainStrike.Instance.ExchangeType)
            {
                case ChainStrike.AuthExchangeType.NONE:
                    throw new NotImplementedException();
                case ChainStrike.AuthExchangeType.PRE_SHARED_KEY:
                    // first verify and decode the incoming token, and retrieve the hive user ID
                    var hiveUser = GetHiveUserFromToken(authToken);
                    // then create a game token
                    return JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrike.Instance.GameSecret)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds())
                        .AddClaim("user_id", user.UserID)
                        .AddClaim("hive_user", hiveUser)
                        .Encode();
                case ChainStrike.AuthExchangeType.TOKEN_EXCHANGE:
                    throw new NotImplementedException();
            }
            return null;
        }

        public static int GetHiveUserFromToken(string authToken)
        {
            var decoded = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrike.Instance.AuthSecret)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode<AuthToken>(authToken);

            return decoded.User_Id;
        }
    }
}