using CSPS.Chat;
using CSPS.Chat.Data;
using CSPS.Data;
using GenHTTP.Api.Content;
using GenHTTP.Api.Protocol;
using GenHTTP.Engine.Internal;
using GenHTTP.Modules.Basics;
using GenHTTP.Modules.IO;
using GenHTTP.Modules.Layouting;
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

            var authenticationType = ChainStrikeConfigManager.InitializeConfiguration();
            Console.WriteLine($"Initialized authentication using {authenticationType} provider.");

            // spawn chat server
            _ = Task.Run(ChatServer.RunChatServer);

            var (address, port) = GetGameServerConfig();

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
                case "/show_user_guild_chat.php":
                    response = JsonConvert.SerializeObject(new ChatHistory() { MessageList = new() }, ChainStrikeConfigManager.Serializer);
                    break;
                case "/show_user_whisper_last_count.php":
                    response = JsonConvert.SerializeObject(new WhisperHistory() { Info = new() }, ChainStrikeConfigManager.Serializer);
                    break;
                case "/SendChatAcquire":
                    var notify = JsonConvert.DeserializeObject<ChatNotify>(content, ChainStrikeConfigManager.Serializer);
                    if (notify != null) ChatServer.AcquireMessage(notify);
                    response = "{}";
                    break;
                default:
                    return request.Respond().Status(404, "No such chat endpoint").Build();
            }
            Console.WriteLine($"ChatServer :: WebRequest {request.Target.GetRemaining()}: {response}");
            return request.Respond()
                    .Content(response)
                    .Type(ContentType.ApplicationJson)
                    .Build();
        }

        public ValueTask PrepareAsync() => ValueTask.CompletedTask;

        ValueTask<ulong?> checkSumProvider()
        {
            return new ValueTask<ulong?>(555);
        }
    }
}
