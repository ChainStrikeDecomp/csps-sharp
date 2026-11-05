using CSPS.Data;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;

namespace CSPS.Manager
{
    public class AuthManager
    {
        public static string DoAuthExchange(string authToken, GameUserInfo user)
        {
            switch (ChainStrikeConfigManager.Instance.ExchangeType)
            {
                case ChainStrikeConfigManager.AuthExchangeType.NONE:
                    throw new NotImplementedException();
                case ChainStrikeConfigManager.AuthExchangeType.LOCAL_KEY:
                    if (authToken != ChainStrikeConfigManager.Instance.AuthSecret)
                    {
                        throw new UnauthorizedAccessException();
                    }
                    return JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrikeConfigManager.Instance.GameSecret)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24 * 7).ToUnixTimeSeconds())
                        .AddClaim("start_at", user.LastLoginTime)
                        .AddClaim("user_id", user.UserID)
                        .AddClaim("hive_user", user.HiveID)
                        .Encode();
                case ChainStrikeConfigManager.AuthExchangeType.PRE_SHARED_KEY:
                    // first verify and decode the incoming token, and retrieve the hive user ID
                    var hiveToken = DecodeHiveToken(authToken);
                    // then create a game token
                    return JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrikeConfigManager.Instance.GameSecret)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24 * 7).ToUnixTimeSeconds())
                        .AddClaim("start_at", user.LastLoginTime)
                        .AddClaim("user_id", user.UserID)
                        .AddClaim("hive_user", hiveToken.User_Id)
                        .Encode();
                case ChainStrikeConfigManager.AuthExchangeType.TOKEN_EXCHANGE:
                    throw new NotImplementedException();
            }
            return null;
        }

        public static string CreateHiveToken(AuthToken token)
        {
            return JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrikeConfigManager.Instance.AuthSecret)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds())
                        .AddClaim("user_id", token.User_Id)
                        .Encode();
        }

        public static string CreateAdminToken()
        {
            return JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrikeConfigManager.Instance.AdminSecret)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddMinutes(1).ToUnixTimeSeconds())
                        .Encode();
        }

        public static AuthToken DecodeHiveToken(string authToken)
        {
            if (ChainStrikeConfigManager.Instance.ExchangeType == ChainStrikeConfigManager.AuthExchangeType.LOCAL_KEY && authToken == ChainStrikeConfigManager.Instance.AuthSecret)
            {
                return new()
                {
                    User_Id = 0,
                    Exp = int.MaxValue
                };
            }
            var decoded = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrikeConfigManager.Instance.AuthSecret)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode<AuthToken>(authToken);

            return decoded;
        }

        public static GameToken DecodeGameToken(string authToken)
        {
            var decoded = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrikeConfigManager.Instance.GameSecret)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode<GameToken>(authToken);

            return decoded;
        }

        public static ChatToken DecodeChatToken(string authToken)
        {
            var decoded = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrikeConfigManager.Instance.ChatSecret)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode<ChatToken>(authToken);

            return decoded;
        }

        public static bool DecodeAdminToken(string authToken)
        {
            try
            {
                JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(ChainStrikeConfigManager.Instance.AdminSecret)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode(authToken);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}