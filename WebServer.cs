using CSPS.Auth.Data;
using CSPS.Chat;
using CSPS.Chat.Data;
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
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Patch;
using System.Configuration;
using System.Text;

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

            // spawn chat server
            _ = Task.Run(ChatServer.RunChatServer);

            var patch = provider.ExecuteQuery<ServerPatch>("SELECT * FROM server_patch WHERE id IN (SELECT MAX(id) FROM server_patch);")[0].PatchVersion;

            var authenticationKey = ConfigurationManager.AppSettings.Get("AuthenticationKey");
            var gameKey = ConfigurationManager.AppSettings.Get("GameKey");
            var chatKey = ConfigurationManager.AppSettings.Get("ChatKey");

            if (authenticationKey == null || authenticationKey.Length == 0)
                authenticationKey = Environment.GetEnvironmentVariable("AUTH_SECRET_KEY");

            if (gameKey == null || gameKey.Length == 0)
                gameKey = Environment.GetEnvironmentVariable("GAME_SECRET_KEY");

            if (chatKey == null || chatKey.Length == 0)
                chatKey = Environment.GetEnvironmentVariable("CHAT_SECRET_KEY");

            if (authenticationKey == null || authenticationKey.Length == 0)
                throw new Exception("Authentication key secret was not found, either specify a value for AuthenticationKey or provide the AUTH_SECRET_KEY environment variable.");

            if (gameKey == null || gameKey.Length == 0)
                throw new Exception("Game key secret was not found, either specify a value for GameKey or provide the GAME_SECRET_KEY environment variable.");

            if (chatKey == null || chatKey.Length == 0)
                throw new Exception("Game key secret was not found, either specify a value for ChatKey or provide the CHAT_SECRET_KEY environment variable.");

            var authenticationType = ConfigurationManager.AppSettings.Get("AuthenticationProvider");
            switch (authenticationType)
            {
                case "LOCAL":
                    instance.SetLocalKey(authenticationKey);
                    instance.SetSecretKey(gameKey);
                    instance.SetChatKey(gameKey);
                    break;
                case "PRE_SHARED_KEY":
                    instance.SetAuthServerKey(authenticationKey);
                    instance.SetSecretKey(gameKey);
                    instance.SetChatKey(gameKey);
                    break;
                default:
                    throw new NotImplementedException($"Unsupported value for AuthenticationProvider: {authenticationType}");
            }

            Console.WriteLine($"Initialized authentication using {authenticationType} provider.");

            var address = ConfigurationManager.AppSettings.Get("ListenAddress") ?? "127.0.0.1";
            var port = ConfigurationManager.AppSettings.Get("ListenPort") ?? "8080";

            if (address == "localhost") address = "127.0.0.1";

            // get identity providers
            var providers = new List<int>();
            if (ConfigurationManager.AppSettings.Get("Provider.Local") == "enabled")
            {
                providers.Add(AuthConstants.PROVIDER_LOCAL);
            }
            if (ConfigurationManager.AppSettings.Get("Provider.LocalOther") == "enabled")
            {
                providers.Add(AuthConstants.PROVIDER_LOCAL_OTHER);
            }
            if (ConfigurationManager.AppSettings.Get("Provider.Unity") == "enabled")
            {
                providers.Add(AuthConstants.PROVIDER_UNITY);
            }
            if (ConfigurationManager.AppSettings.Get("Provider.Guest") == "enabled")
            {
                providers.Add(AuthConstants.PROVIDER_GUEST);
            }

            var bundleLayout = Layout.Create().Add(new BundleHandler(patch));
            var api = Layout.Create()
                .Add("/Game/gateway.php", new GatewayHandler())
                .Add("/Report", new ReportHandler())
                .Add("/Bundles", bundleLayout)
                .Add("/Chat", new ChatHandler())
                .Add("/Auth", new AuthHandler(providers, provider));

            Console.WriteLine($"Will launch API service on {address}:{port}");
            await Host.Create()
                .Handler(api)
                .Development()
                .Bind(System.Net.IPAddress.Parse(address), ushort.Parse(port))
                .Console()
                .RunAsync();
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
            foreach(var f in Directory.GetFiles("Bundles"))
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

    public class ChatHandler : IHandler
    {
        private JsonSerializerSettings serializer = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CustomSnakeCaseStrategy()
            },
            Formatting = Formatting.None,
            NullValueHandling = NullValueHandling.Ignore
        };

        public async ValueTask<IResponse?> HandleAsync(IRequest request)
        {
            string response = "{}";

            switch (request.Target.GetRemaining().ToString())
            {
                case "/show_user_guild_chat.php":
                    response = JsonConvert.SerializeObject(new ChatHistory() { MessageList = new() }, serializer);
                    break;
                case "/show_user_whisper_last_count.php":
                    response = JsonConvert.SerializeObject(new WhisperHistory() { Info = new() }, serializer);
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

    public class AuthHandler : IHandler
    {
        private JsonSerializerSettings serializer = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CustomSnakeCaseStrategy()
            },
            Formatting = Formatting.None,
            NullValueHandling = NullValueHandling.Ignore
        };

        private List<int> providers;
        private AbstractDataProvider database;
        private static readonly HttpClient Http = new HttpClient();
        private readonly JsonWebTokenHandler tokenHandler = new JsonWebTokenHandler();

        public AuthHandler(List<int> providers, AbstractDataProvider database)
        {
            this.providers = providers;
            this.database = database;
        }

        public async ValueTask<IResponse?> HandleAsync(IRequest request)
        {
            string response = "{}";

            switch (request.Target.GetRemaining().ToString())
            {
                case "/checkMaintenance":
                    response = JsonConvert.SerializeObject(new CheckMaintenanceInfo() { MaintenanceList = new(), IdentityProviderList = providers }, serializer);
                    break;
                case "/signIn":
                    {
                        using var reader = new StreamReader(request.Content);
                        var text = await reader.ReadToEndAsync();
                        var body = JsonConvert.DeserializeObject<SignInRequest>(text, serializer);

                        if (!providers.Contains(body.ProviderType))
                        {
                            return request.Respond().Status(404, "Requested provider is not enabled.").Build();
                        }

                        // local players can just be signed in with UID 0.
                        // for LOCAL_OTHER, they use the UID provided in the body.
                        if (body.ProviderType == AuthConstants.PROVIDER_LOCAL || body.ProviderType == AuthConstants.PROVIDER_LOCAL_OTHER)
                        {
                            var userId = 0;
                            if (body.ProviderType == AuthConstants.PROVIDER_LOCAL_OTHER)
                            {
                                userId = body.OtherUserID;
                            }
                            response = JsonConvert.SerializeObject(new PlayerInfo()
                            {
                                PlayerToken = AuthManager.CreateHiveToken(new() { User_Id = userId, Exp = int.MaxValue }),
                                DID = userId.ToString(),
                                PlayerID = userId,
                                PlayerName = "Internal",
                                ProviderType = body.ProviderType,
                                ProviderUser = $"{body.ProviderType}::Internal_Local::{userId}"
                            }, serializer);
                        }
                        else if (body.ProviderType == AuthConstants.PROVIDER_UNITY)
                        {
                            // verify Unity token
                            var jwksText = await Http.GetStringAsync("https://player-auth.services.api.unity.com/.well-known/jwks.json");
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

                            var result = await tokenHandler.ValidateTokenAsync(body.AccessToken, parameters);

                            if (!result.IsValid)
                            {
                                return request.Respond().Status(403, "Invalid authentication token").Build();
                            }

                            var jwtToken = result.SecurityToken as JsonWebToken;
                            string playerId = jwtToken?.Subject ?? "";

                            if (string.IsNullOrEmpty(playerId))
                            {
                                return request.Respond().Status(403, "Invalid authentication ID").Build();
                            }

                            // lookup the user ID, or create a new user if needed.
                            var hiveUser = UserManager.CreateOrUpdateHiveProviderUser(playerId, database);
                            if (hiveUser == null)
                            {
                                return request.Respond().Status(500, "Hive user is invalid").Build();
                            }

                            response = JsonConvert.SerializeObject(new PlayerInfo()
                            {
                                PlayerToken = AuthManager.CreateHiveToken(new() { User_Id = hiveUser.PlayerID, Exp = int.MaxValue }),
                                DID = hiveUser.PlayerID.ToString(),
                                PlayerID = hiveUser.PlayerID,
                                PlayerName = "Internal",
                                ProviderType = body.ProviderType,
                                ProviderUser = $"{body.ProviderType}::Provider::{hiveUser.ProviderID}"
                            }, serializer);
                        }
                        else
                        {
                            return request.Respond().Status(404, "No such auth provider implementation").Build();
                        }
                    }
                    break;
                default:
                    return request.Respond().Status(404, "No such auth endpoint").Build();
            }
            Console.WriteLine($"AuthServer :: WebRequest {request.Target.GetRemaining()}: {response}");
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

            var errorCode = ResultConstants.RESULT_SUCCESS;
            var resultContent = string.Empty;
            var endpointName = content["api_name"] as string;
            if (Enum.TryParse<RequestType>(endpointName, false, out var endpointType))
            {
                resultContent = ChainStrike.Instance.MakeRequestLocal(endpointType, headerString, contentString, out errorCode);
            }
            else
            {
                resultContent = ChainStrike.Instance.GetEndpointError(endpointName);
                errorCode = ResultConstants.RESULT_ERROR;
            }

            Console.WriteLine($"Response: {resultContent}");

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
}
