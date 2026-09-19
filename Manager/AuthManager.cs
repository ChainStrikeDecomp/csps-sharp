using CSPS.Data.DBO;
using GenHTTP.Api.Content.Authentication;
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
                case ChainStrike.AuthExchangeType.LOCAL_KEY:
                    if (authToken != ChainStrike.Instance.AuthSecret)
                    {
                        throw new UnauthorizedAccessException();
                    }
                    return JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrike.Instance.GameSecret)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds())
                        .AddClaim("user_id", user.UserID)
                        .AddClaim("hive_user", user.HiveID)
                        .Encode();
                case ChainStrike.AuthExchangeType.PRE_SHARED_KEY:
                    // first verify and decode the incoming token, and retrieve the hive user ID
                    var hiveToken = DecodeHiveToken(authToken);
                    // then create a game token
                    return JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrike.Instance.GameSecret)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds())
                        .AddClaim("user_id", user.UserID)
                        .AddClaim("hive_user", hiveToken.User_Id)
                        .Encode();
                case ChainStrike.AuthExchangeType.TOKEN_EXCHANGE:
                    throw new NotImplementedException();
            }
            return null;
        }

        public static string CreateHiveToken(AuthToken token)
        {
            return JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrike.Instance.AuthSecret)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds())
                        .AddClaim("user_id", token.User_Id)
                        .Encode();
        }

        public static AuthToken DecodeHiveToken(string authToken)
        {
            if (ChainStrike.Instance.ExchangeType == ChainStrike.AuthExchangeType.LOCAL_KEY && authToken == ChainStrike.Instance.AuthSecret)
            {
                return new()
                {
                    User_Id = 0,
                    Exp = int.MaxValue
                };
            }
            var decoded = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrike.Instance.AuthSecret)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode<AuthToken>(authToken);

            return decoded;
        }

        public static GameToken DecodeGameToken(string authToken)
        {
            var decoded = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrike.Instance.GameSecret)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode<GameToken>(authToken);

            return decoded;
        }

        public static ChatToken DecodeChatToken(string authToken)
        {
            var decoded = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrike.Instance.ChatSecret)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode<ChatToken>(authToken);

            return decoded;
        }
    }
}