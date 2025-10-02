using System.Configuration;
using GenHTTP.Modules.Layouting;
using GenHTTP.Modules.Functional;
using GenHTTP.Engine.Internal;
using GenHTTP.Api.Content;
using GenHTTP.Api.Protocol;
using GenHTTP.Modules.IO;
using System.Reflection;
using System.Text;
using GenHTTP.Modules.IO.Streaming;

namespace CSPS
{
    public class WebServer
    {
        public static async Task Main(string[] args)
        {
            AbstractDataProvider? provider = null;

            var providerType = ConfigurationManager.AppSettings.Get("DatabaseProvider");
            switch (providerType)
            {
                case "SQLITE":
                    var databasePath = ConfigurationManager.AppSettings.Get("DatabasePath");
                    if (databasePath == null || databasePath.Length == 0)
                        throw new Exception("DatabasePath must be specified in order to use SQLITE provider.");
                    provider = new SQLiteDataProvider(databasePath);
                    break;
                default:
                    throw new NotImplementedException($"Unsupported value for DatabaseProvider: {providerType}");
            }
            
            var instance = new ChainStrike(provider);
            Console.WriteLine($"Initialized ChainStrike service using {providerType} provider.");

            var authenticationKey = ConfigurationManager.AppSettings.Get("AuthenticationKey");
            var gameKey = ConfigurationManager.AppSettings.Get("GameKey");

            if (authenticationKey == null || authenticationKey.Length == 0)
                authenticationKey = Environment.GetEnvironmentVariable("AUTH_SECRET_KEY");

            if (gameKey == null || gameKey.Length == 0)
                gameKey = Environment.GetEnvironmentVariable("GAME_SECRET_KEY");

            if (authenticationKey == null || authenticationKey.Length == 0)
                throw new Exception("Authentication key secret was not found, either specify a value for AuthenticationKey or provide the AUTH_SECRET_KEY environment variable.");

            if (gameKey == null || gameKey.Length == 0)
                throw new Exception("Game key secret was not found, either specify a value for GameKey or provide the GAME_SECRET_KEY environment variable.");

            var authenticationType = ConfigurationManager.AppSettings.Get("AuthenticationProvider");
            switch (authenticationType)
            {
                case "LOCAL":
                    instance.SetLocalKey(authenticationKey);
                    instance.SetSecretKey(gameKey);
                    break;
                case "PRE_SHARED_KEY":
                    instance.SetAuthServerKey(authenticationKey);
                    instance.SetSecretKey(gameKey);
                    break;
                default:
                    throw new NotImplementedException($"Unsupported value for AuthenticationProvider: {authenticationType}");
            }

            Console.WriteLine($"Initialized authentication using {authenticationType} provider.");

            var address = ConfigurationManager.AppSettings.Get("ListenAddress") ?? "127.0.0.1";
            var port = ConfigurationManager.AppSettings.Get("ListenPort") ?? "8080";

            if (address == "localhost") address = "127.0.0.1";

            var api = Layout.Create().Add("/Game/gateway.php", new GatewayHandler());

            Console.WriteLine($"Will launch API service on {address}:{port}");
            await Host.Create()
                .Handler(api)
                .Development()
                .Bind(System.Net.IPAddress.Parse(address), ushort.Parse(port))
                .Console()
                .RunAsync();
        }
    }

    public class GatewayHandler : IHandler
    {
        private bool useEncryption;

        public GatewayHandler(bool useEncryption = false)
        {
            this.useEncryption = useEncryption;
        }

        private static string CreateHeader(long seq, int error = 200, int type = 0)
        {
            return $"{{ \"key\": \"generic-key\", \"seq\": {seq + 1}, \"error\": {error}, \"type\": {type} }}";
        }

        public async ValueTask<IResponse?> HandleAsync(IRequest request)
        {
            var headerBytes = new byte[] { };
            var bodyBytes = new byte[] { };
            if (request.Content != null)
            {
                byte[] buff = new byte[request.Content.Length];
                request.Content.ReadExactly(buff);

                byte[] len = buff.Take(4).ToArray();
                if (!BitConverter.IsLittleEndian)
                    Array.Reverse(len);

                int hlen = BitConverter.ToInt32(len, 0);

                headerBytes = buff.Skip(4).Take(hlen).ToArray();
                bodyBytes = buff.Skip(4).Skip(hlen).ToArray();
            }

            var headerString = string.Empty;
            var contentString = string.Empty;
            if (useEncryption)
            {
                throw new NotImplementedException("Body encryption is not yet supported.");
            } else
            {
                headerString = Encoding.UTF8.GetString(headerBytes);
                contentString = Encoding.UTF8.GetString(bodyBytes);
            }

            Console.WriteLine($"Request: {contentString}");

            var header = MiniJSON.Json.Deserialize(headerString) as Dictionary<string, object>;
            var content = MiniJSON.Json.Deserialize(contentString) as Dictionary<string, object>;
            if (content == null || !content.ContainsKey("api_name"))
                throw new NotImplementedException("All gateway requests must include api_name.");

            var endpointName = content["api_name"] as string;
            var endpointType = Enum.Parse<ChainStrike.RequestType>(endpointName);

            var resultContent = ChainStrike.Instance.MakeRequestLocal(endpointType, headerString, contentString);

            Console.WriteLine($"Response: {resultContent}");

            var headerData = CreateHeader((long)header["seq"]);
            var headerLen = BitConverter.GetBytes((short)headerData.Length);
            if (!BitConverter.IsLittleEndian)
                Array.Reverse(headerLen);

            byte[] result = new byte[2 + headerData.Length + resultContent.Length];
            Buffer.BlockCopy(headerLen, 0, result, 0, 2);
            Buffer.BlockCopy(Encoding.UTF8.GetBytes(headerData), 0, result, 2, headerData.Length);
            Buffer.BlockCopy(Encoding.UTF8.GetBytes(resultContent), 0, result, 2 + headerData.Length, resultContent.Length);

            return request.Respond()
                        .Content(Encoding.UTF8.GetString(result))
                        .Type(new FlexibleContentType(ContentType.ApplicationJson))
                        .Build();
        }

        public ValueTask PrepareAsync() => ValueTask.CompletedTask;

        ValueTask<ulong?> checkSumProvider()
        {
            return new ValueTask<ulong?>(555);
        }
    }
}
