using CSPS.Chat;
using CSPS.Chat.Data;
using CSPS.Chat.Handler;
using CSPS.Data;
using CSPS.Manager;
using GenHTTP.Api.Content;
using GenHTTP.Api.Protocol;
using GenHTTP.Engine.Internal;
using GenHTTP.Modules.Basics;
using GenHTTP.Modules.IO;
using GenHTTP.Modules.Layouting;
using MiniJSON;
using Newtonsoft.Json;
using System.Configuration;
using System.Text;
using ContentType = GenHTTP.Api.Protocol.ContentType;

namespace CSPS
{
    public class ChatWebService
    {
        public static async Task Main(string[] args)
        {
            // global configurations
            var provider = ChainStrikeConfigManager.InitializeProvider();
            _ = new ChainStrikeConfigManager(provider);
            await ChainStrikeConfigManager.Provider.Connect();

            var authenticationType = ChainStrikeConfigManager.InitializeConfiguration();
            Console.WriteLine($"Initialized authentication using {authenticationType} provider.");

            // spawn chat server
            _ = Task.Run(ChatServer.RunChatServer);

            var (address, port) = GetGameServerConfig();
            await InitializeDatabase();

            var api = Layout.Create()
                .Add("/Chat", new ChatHandler());

            Console.WriteLine($"Will launch API service on {address}:{port}");
            await Host.Create()
                .Handler(api)
                .Development()
                .Bind(System.Net.IPAddress.Parse(address), ushort.Parse(port))
                .Console()
                .RunAsync();
        }

        public static (string address, string port) GetGameServerConfig()
        {
            var address = ConfigurationManager.AppSettings.Get("ListenAddress") ?? "127.0.0.1";
            var port = ConfigurationManager.AppSettings.Get("ListenPort") ?? "8081";
            if (address == "localhost") address = "127.0.0.1";

            return (address, port);
        }

        public static async Task InitializeDatabase()
        {
            var provider = ChainStrikeConfigManager.Provider;

            await provider.ExecuteQueryNoResult($@"
CREATE TABLE IF NOT EXISTS chat_whisper_history
(sender INTEGER, receiver INTEGER, last_read_timestamp INTEGER, last_send_timestamp INTEGER,
{provider.PrimaryKey("chat_whisper_history", "sender", "receiver")});");

            await provider.ExecuteQueryNoResult($@"
CREATE TABLE IF NOT EXISTS chat_whisper_messages
(message_id {provider.AutoIncrement}, sender INTEGER, receiver INTEGER, send_timestamp INTEGER, message TEXT);");
        }
    }

    public class ChatHandler : IHandler
    {
        public async ValueTask<IResponse?> HandleAsync(IRequest request)
        {
            string content = "{}";
            if (request.Content != null)
            {
                using var reader = new StreamReader(request.Content, Encoding.UTF8);
                content = reader.ReadToEnd();
            }

            string response = "{}";

            switch (request.Target.GetRemaining().ToString())
            {
                case "/health":
                    response = "{}";
                    break;
                case "/show_user_guild_chat.php":
                    response = await ProcessChatWebRequest<GuildHistoryRequest, GuildHistory>(GuildChatHandler.GetChatHistory, content);
                    break;
                case "/show_user_whisper_last_count.php":
                    response = await ProcessChatWebRequest<WhisperTimestampRequest, WhisperTimestamp>(WhisperTimestampHandler.GetWhisperTimestamps, content);
                    break;
                case "/show_user_whisper.php":
                    response = await ProcessChatWebRequest<WhisperHistoryRequest, WhisperHistory>(WhisperHistoryHandler.GetChatHistory, content);
                    break;
                case "/SendChatAcquire":
                    var notify = JsonConvert.DeserializeObject<ChatNotify>(content, ChainStrikeConfigManager.Serializer);
                    if (notify != null) 
                        await ChatServer.AcquireMessage(notify);
                    else
                        Console.WriteLine($"ChatServer :: IncomingAcquire Rejected :: {content}");
                    response = "{}";
                    break;
                default:
                    return request.Respond().Status(404, "No such chat endpoint").Build();
            }
            return request.Respond()
                    .Content(response)
                    .Type(ContentType.ApplicationJson)
                    .Build();
        }

        public static async Task<string> ProcessChatWebRequest<T, R>(Func<T, ChatToken, Task<R>> handler, string content)
        {
            if (Json.Deserialize(content) is not Dictionary<string, object> requestMini || !requestMini.TryGetValue("login_key", out var value) || value is not string tokenString)
            {
                throw new Exception("Could not extract login_key from chat web request.");
            }

            var chatToken = AuthManager.DecodeChatToken(tokenString);

            var request = JsonConvert.DeserializeObject<T>(content, ChainStrikeConfigManager.Serializer);
            if (request == null)
            {
                throw new Exception($"Couldn't convert request body to type {typeof(T)}.");
            }

            return JsonConvert.SerializeObject(await handler(request, chatToken), ChainStrikeConfigManager.Serializer);
        }

        public ValueTask PrepareAsync() => ValueTask.CompletedTask;

        ValueTask<ulong?> checkSumProvider()
        {
            return new ValueTask<ulong?>(555);
        }
    }
}
