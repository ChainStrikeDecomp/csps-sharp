using CSPS.Auth.Data;
using CSPS.Data;
using CSPS.Data.DBO;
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
using System.Configuration;
using ContentType = GenHTTP.Api.Protocol.ContentType;

namespace CSPS
{
    public class AuthService
    {
        public static Func<string, Task<HiveUserInfo?>> GetHiveUser = (_) => throw new Exception();
        private static HttpClient client = new HttpClient();

        public static async Task Main(string[] args)
        {
            // global configurations
            var provider = ChainStrikeConfigManager.InitializeProvider();
            _ = new ChainStrikeConfigManager(provider);
            await ChainStrikeConfigManager.Provider.Connect();

            await CreateDatabase(provider);

            var authenticationType = ChainStrikeConfigManager.InitializeConfiguration();
            Console.WriteLine($"Initialized authentication using {authenticationType} provider.");

            var (address, port) = GetGameServerConfig();
            var providers = GetProviders();

            var api = Layout.Create()
                .Add("/Auth", new AuthHandler(providers));

            GetHiveUser = async (id) => await GetHiveUserRemote(id, await provider.StartTransaction());

            Console.WriteLine($"Will launch API service on {address}:{port}");
            await Host.Create()
                .Handler(api)
                .Development()
                .Bind(System.Net.IPAddress.Parse(address), ushort.Parse(port))
                .Console()
                .RunAsync();
        }

        private static async Task CreateDatabase(AbstractDataProvider provider)
        {
            var transaction = await provider.StartTransaction();
            try
            {
                await transaction.ExecuteQueryNoResult($"CREATE TABLE server_config (id {transaction.AutoIncrement}, config_name TEXT, config_value TEXT);");
                await transaction.ExecuteQueryNoResult($"INSERT INTO server_config (config_name, config_value) VALUES ('service_url', 'http://localhost:8080/Game');");
                await transaction.Commit();
                Console.WriteLine("Finished creating auth service database.");
            }
            catch
            {
                // pass, error means it already exists
                await transaction.Rollback();
            }
            await transaction.Shutdown();
        }

        private static async Task<HiveUserInfo?> GetHiveUserRemote(string providerID, AbstractDataProvider provider)
        {
            var config = (await provider.ExecuteQuery<ServerConfigItem>("SELECT * FROM server_config WHERE config_name = 'service_url';")).First();
            var gameUrl = config.ConfigValue.Replace("/gateway.php", "");

            var token = AuthManager.CreateAdminToken();
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{gameUrl}/GetProviderUser?userID={providerID}");
            request.Headers.Add("Authorization", $"Bearer {token}");
            using var response = client.Send(request);
            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<HiveUserInfo>(response.Content.ReadAsStringAsync().Result, ChainStrikeConfigManager.Serializer);
        }

        public static (string address, string port) GetGameServerConfig()
        {
            var address = ConfigurationManager.AppSettings.Get("ListenAddress") ?? "127.0.0.1";
            var port = ConfigurationManager.AppSettings.Get("ListenPort") ?? "8082";
            if (address == "localhost") address = "127.0.0.1";

            return (address, port);
        }

        public static List<int> GetProviders()
        {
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
            return providers;
        }
    }

    public class AuthHandler : IHandler
    {
        private List<int> providers;
        private static readonly HttpClient Http = new HttpClient();
        private readonly JsonWebTokenHandler tokenHandler = new JsonWebTokenHandler();

        public AuthHandler(List<int> providers)
        {
            this.providers = providers;
        }

        public async ValueTask<IResponse?> HandleAsync(IRequest request)
        {
            string response = "{}";

            try
            {
                switch (request.Target.GetRemaining().ToString())
                {
                    case "/checkMaintenance":
                        response = JsonConvert.SerializeObject(new CheckMaintenanceInfo() { MaintenanceList = new(), IdentityProviderList = providers }, ChainStrikeConfigManager.Serializer);
                        break;
                    case "/signIn":
                        {
                            using var reader = new StreamReader(request.Content);
                            var text = await reader.ReadToEndAsync();
                            var body = JsonConvert.DeserializeObject<SignInRequest>(text, ChainStrikeConfigManager.Serializer);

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
                                }, ChainStrikeConfigManager.Serializer);
                            }
                            else if (body.ProviderType == AuthConstants.PROVIDER_UNITY || body.ProviderType == AuthConstants.PROVIDER_GUEST)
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
                                var hiveUser = await AuthService.GetHiveUser(playerId);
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
                                }, ChainStrikeConfigManager.Serializer);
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
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return request.Respond()
                        .Status(ResponseStatus.InternalServerError)
                        .Build();
            }
        }

        public ValueTask PrepareAsync() => ValueTask.CompletedTask;

        ValueTask<ulong?> checkSumProvider()
        {
            return new ValueTask<ulong?>(555);
        }
    }
}
