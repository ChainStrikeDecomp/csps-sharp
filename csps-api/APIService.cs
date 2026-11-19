using CSPS.Chat;
using CSPS.Data;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Manager;
using CSPS.Shared;
using GenHTTP.Api.Content;
using GenHTTP.Api.Protocol;
using GenHTTP.Engine.Internal;
using GenHTTP.Modules.Basics;
using GenHTTP.Modules.IO;
using GenHTTP.Modules.Layouting;
using GenHTTP.Modules.Layouting.Provider;
using Newtonsoft.Json;
using Patch;
using System.Configuration;
using System.Net.Http.Json;
using System.Text;
using System.Text.RegularExpressions;
using ContentType = GenHTTP.Api.Protocol.ContentType;

namespace CSPS
{
    public class APIService
    {
        public static Func<ChatNotify, Task> SendAcquire = (_) => throw new Exception();
        private static HttpClient client = new HttpClient();

        public static async Task Main(string[] args)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            // global configurations
            var provider = ChainStrikeConfigManager.InitializeProvider();

            _ = new ChainStrike(provider);
            await ChainStrikeConfigManager.Provider.Connect();
            await provider.StartUpgrade();
            await Upgrader.UpgradeDatabase(provider);
            Console.WriteLine($"Initialized ChainStrike service using {provider.GetType().Name} provider.");

            var authenticationType = ChainStrikeConfigManager.InitializeConfiguration();
            Console.WriteLine($"Initialized authentication using {authenticationType} provider.");

            // start background tasks
            _ = Task.Run(ChainStrike.BackgroundTasks);

            // API service configuration
            var (address, port) = GetGameServerConfig();

            var api = Layout.Create()
                .Add("/Game", GetGameCommLayout())
                .Add("/Report", new ReportHandler())
                .Add("/Bundles", await GetBundleLayout());

            SendAcquire = async (message) => await SendAcquireRemote(message, provider);

            Console.WriteLine($"Will launch API service on {address}:{port}");
            await Host.Create()
                .Handler(api)
                .Development()
                .Bind(System.Net.IPAddress.Parse(address), ushort.Parse(port))
                .Console()
                .RunAsync();
        }

        private static async Task SendAcquireRemote(ChatNotify message, AbstractDataProvider provider)
        {
            var config = (await provider.ExecuteQuery<ServerConfigItem>("SELECT * FROM server_config WHERE config_name = 'chat_web_url';")).First();
            var gameUrl = config.ConfigValue;

            var token = AuthManager.CreateAdminToken();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{gameUrl}/SendChatAcquire");
            request.Headers.Add("Authorization", $"Bearer {token}");
            request.Content = new StringContent(JsonConvert.SerializeObject(message, ChainStrikeConfigManager.Serializer), Encoding.UTF8, "application/json");

            try 
            {
                using var response = client.Send(request);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception)
            {
            }
        }

        public static async Task<LayoutBuilder> GetBundleLayout()
        {
            var result = await ChainStrikeConfigManager.Provider.ExecuteQuery<ServerPatch>("SELECT * FROM server_patch WHERE id IN (SELECT MAX(id) FROM server_patch);");
            var patch = result[0].PatchVersion;
            return Layout.Create().Add(new BundleHandler(patch));
        }

        public static LayoutBuilder GetGameCommLayout()
        {
            return Layout.Create().Add(new GameCommHandler()).Add("gateway.php", new GatewayHandler());
        }

        public static (string address, string port) GetGameServerConfig()
        {
            var address = ConfigurationManager.AppSettings.Get("ListenAddress") ?? "127.0.0.1";
            var port = ConfigurationManager.AppSettings.Get("ListenPort") ?? "8080";
            if (address == "localhost") address = "127.0.0.1";

            return (address, port);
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
            // set type to 'Custom' for custom error messages.
            // otherwise set to 'ReStart'.
            if (error == ResultConstants.RESULT_ERROR || error == ResultConstants.RESULT_RESTART)
                type = 2;
            else if (error != ResultConstants.RESULT_SUCCESS)
                type = 1;

            return $"{{ \"seq\": {seq + 1}, \"error\": {error}, \"type\": {type} }}";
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
            }
            else
            {
                headerString = Encoding.UTF8.GetString(headerBytes);
                contentString = Encoding.UTF8.GetString(bodyBytes);
            }

            var header = MiniJSON.Json.Deserialize(headerString) as Dictionary<string, object>;
            var content = MiniJSON.Json.Deserialize(contentString) as Dictionary<string, object>;
            if (content == null || !content.ContainsKey("api_name"))
                throw new NotImplementedException("All gateway requests must include api_name.");

            var errorCode = ResultConstants.RESULT_SUCCESS;
            var resultContent = string.Empty;
            var endpointName = content["api_name"] as string;
            if (Enum.TryParse<RequestType>(endpointName, false, out var endpointType))
            {
                Console.WriteLine($"ApiService :: Endpoint Request :: {endpointType}");
                (errorCode, resultContent) = await ChainStrike.Instance.MakeRequestLocal(endpointType, headerString, contentString);
            }
            else
            {
                resultContent = ChainStrike.Instance.GetEndpointError(endpointName);
                errorCode = ResultConstants.RESULT_ERROR;
            }

            var headerData = CreateHeader((long)header["seq"], errorCode);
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

    class BinaryContent : IResponseContent
    {
        byte[] content;

        public BinaryContent(byte[] content)
        {
            this.content = content;
        }

        public ulong? Length => (ulong)content.Length;

        public ValueTask<ulong?> CalculateChecksumAsync()
        {
            return new(Length);
        }

        public ValueTask WriteAsync(Stream target, uint bufferSize)
        {
            target.Write(content);
            return ValueTask.CompletedTask;
        }
    }

    public class BundleHandler : IHandler
    {
        private VersionIndexer index = new();
        private BundleDatas bundleData = new();
        private Information information = new();

        public BundleHandler(string patchVersion)
        {
            foreach (var f in Directory.GetFiles("Bundles"))
            {
                var fn = Path.GetFileName(f).Replace(".txt", "");
                if (fn == "bundle_datas") continue;
                bundleData.asset_list.Add(new()
                {
                    path = $"table/{fn}",
                    bundle_name = $"{fn}.txt"
                });

                information.AddFileInfo(new(f), patchVersion, null);
            }

            File.WriteAllText("Bundles/bundle_datas.txt", JsonConvert.SerializeObject(bundleData));
            information.AddFileInfo(new("Bundles/bundle_datas.txt"), patchVersion, null);

            index.mVersions = new()
            {
                { patchVersion, "patch_datas.inf" }
            };

            Console.WriteLine($"Loaded {information.Count} patch files.");
        }

        public async ValueTask<IResponse?> HandleAsync(IRequest request)
        {
            // for local bundles, we don't really care about the version requested, we just serve whatever bundles are in this server.
            var targetFile = request.Target.GetRemaining().ToString().Split("/")[^1];
            Console.WriteLine($"Received bundle request for target file {targetFile}");

            string content = "{}";
            if (targetFile.EndsWith(".idx"))
            {
                content = JsonConvert.SerializeObject(index);
            }
            else if (targetFile == "patch_datas.inf")
            {
                content = JsonConvert.SerializeObject(information);
            }
            else if (targetFile.EndsWith(".txt") && File.Exists($"Bundles/{targetFile}"))
            {
                content = File.ReadAllText($"Bundles/{targetFile}");
            }
            else if (targetFile.EndsWith(".bytes") && File.Exists($"Bundles/{targetFile}"))
            {
                return request.Respond()
                        .Content(new BinaryContent(File.ReadAllBytes($"Bundles/{targetFile}")))
                        .Type(ContentType.ApplicationOctetStream)
                        .Build();
            }
            else
            {
                throw new Exception($"No such target {targetFile} for bundle download.");
            }

            return request.Respond()
                        .Content(content)
                        .Type(ContentType.ApplicationJson)
                        .Build();
        }

        public ValueTask PrepareAsync() => ValueTask.CompletedTask;

        ValueTask<ulong?> checkSumProvider()
        {
            return new ValueTask<ulong?>(555);
        }
    }

    public class GameCommHandler : IHandler
    {
        public GameCommHandler()
        {
        }

        public async ValueTask<IResponse?> HandleAsync(IRequest request)
        {
            try 
            {
                if (request.Target.GetRemaining().ToString().Split("/")[^1] == "health")
                    return request.Respond()
                            .Content("OK")
                            .Build();

                var token = request.Headers["Authorization"].Replace("Bearer ", "");
                if (!AuthManager.DecodeAdminToken(token))
                {
                    return request.Respond()
                            .Status(ResponseStatus.Unauthorized)
                            .Type(ContentType.ApplicationJson)
                            .Build();
                }

                var endpoint = request.Target.GetRemaining().ToString().Split("/")[^1];
                var param = request.Query;

                var content = endpoint switch
                {
                    "GetProviderUser" => await GetProviderHiveUser(param["userID"]),
                    _ => "{}"
                };

                return request.Respond()
                            .Content(content)
                            .Type(ContentType.ApplicationJson)
                            .Build();
            } 
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return request.Respond()
                        .Status(ResponseStatus.InternalServerError)
                        .Build();
            }
            
        }

        private static async Task<string> GetProviderHiveUser(string providerID)
        {
            await using var transaction = await ChainStrikeConfigManager.Provider.StartTransaction();
            var result = await UserManager.CreateOrUpdateHiveProviderUser(providerID, transaction);
            await transaction.Commit();
            return JsonConvert.SerializeObject(result, ChainStrikeConfigManager.Serializer);
        }

        public ValueTask PrepareAsync() => ValueTask.CompletedTask;

        ValueTask<ulong?> checkSumProvider()
        {
            return new ValueTask<ulong?>(555);
        }
    }

    public class ReportHandler : IHandler
    {
        public async ValueTask<IResponse?> HandleAsync(IRequest request)
        {
            if (request.Content != null)
            {
                using var memoryStream = new MemoryStream();
                await request.Content.CopyToAsync(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                using var reader = new StreamReader(memoryStream, Encoding.UTF8);
                var content = await reader.ReadToEndAsync();
                var report = JsonConvert.DeserializeObject<CrashReport>(content);
                if (report != null)
                    Console.WriteLine($"Client crash report: {report.DeviceMemory}, {report.GraphicsMemory}:\n{report.Callstack.Replace("\\n", "\n").Replace("\n\n", "\n")}");
            }
            return request.Respond()
                    .Content("OK")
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
