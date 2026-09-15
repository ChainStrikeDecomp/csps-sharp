using CSPS.Data.DBO;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using System;

namespace CSPS.Manager
{
    public class ServiceManager
    {
        public static string GetChatToken(GameToken token, GameUserInfo user)
        {
            // TODO: this should allow for a different ChatSecret for each ChatServerInfo by server_name
            // either the secret should be pre-shared and stored in the DB, or retrieved from the chat server when needed (exchange game token?)
            // for now it will just use GameSecret.

            return JwtBuilder.Create()
                .WithAlgorithm(new HMACSHA256Algorithm())
                .WithSecret(ChainStrike.Instance.ChatSecret)
                .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds())
                .AddClaim("user_id", token.User_Id)
                .AddClaim("hive_user", token.Hive_User)
                .AddClaim("nickname", user.Nickname)
                .Encode();
        }

        public static ChatServerInfo GetChatServerInfo(string gameServerName, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<ChatServerInfo>($"SELECT * FROM chat_server WHERE server_name = {provider.Parameter}", gameServerName);
            if (result.Count != 1) throw new Exception($"Could not find a chat server for game server with name {gameServerName}");
            return result[0];
        }

        public static List<HotTimeEventInfo> GetHotTimeEvents(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            var result = provider.ExecuteQuery<HotTimeEventInfo>($"SELECT * FROM server_hot_time_events WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", timestamp, timestamp);
            return result;
        }

        public static int GetCurrentEventGoodsType(AbstractDataProvider provider)
        {
            // TODO: come from server configuration options
            return 0;
        }
    }
}