using CSPS.Data.Request;
using CSPS.Handler;
using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using CSPS.Data.Response;
using System.Text;
using Newtonsoft.Json;
using MiniJSON;
using Newtonsoft.Json.Serialization;
using CSPS.Shared;

namespace CSPS
{
    public class ChainStrike
    {
        // ChainStrike server can be run with 2 authentication modes.
        // PRE_SHARED_KEY means the secret key for FakeHive JWT tokens is shared between both the game server and the auth server. This is intended for local/offline server case (so that csps-sharp does not need to interface with csps-fh).
        // TOKEN_EXCHANGE means the game server needs to forward the auth token to the auth server to verify it and exchange for a game token. This is intended for live service (as it is more secure overall than pre-shared keys).
        private enum AuthExchangeType
        {
            NONE,
            PRE_SHARED_KEY,
            TOKEN_EXCHANGE
        }

        private readonly AbstractDataProvider _provider;

        private AuthExchangeType _exchangeType = AuthExchangeType.NONE;

        private string authServerKey = "";
        private string authServerURL = "";

        private string _secretKey = Guid.NewGuid().ToString();

        public static ChainStrike Instance;

        private JsonSerializerSettings serializer = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new SnakeCaseNamingStrategy()
            },
            Formatting = Formatting.None
        };

        public ChainStrike(AbstractDataProvider provider)
        {
            _provider = provider;
            _provider.Connect();
            _provider.StartUpgrade();

            UpgradeDatabase();

            Instance = this;
        }

        public void SetAuthServerKey(string key)
        {
            authServerKey = key;
            _exchangeType = AuthExchangeType.PRE_SHARED_KEY;
        }

        public void SetAuthServerURL(string url)
        {
            authServerURL = url;
            _exchangeType = AuthExchangeType.TOKEN_EXCHANGE;
        }

        public void SetSecretKey(string key)
        {
            _secretKey = key;
        }

        public string DoAuthExchange(string authToken)
        {
            var gameToken = "";
            switch (_exchangeType)
            {
                case AuthExchangeType.NONE:
                    throw new NotImplementedException();
                case AuthExchangeType.PRE_SHARED_KEY:
                    // first verify and decode the incoming token
                    var decoded = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(authServerKey)
                        .WithVerifySignature(true)
                        .WithJsonSerializer(new JsonNetSerializer())
                        .Decode<AuthToken>(authToken);

                    gameToken = JwtBuilder.Create()
                        .WithAlgorithm(new HMACSHA256Algorithm())
                        .WithSecret(_secretKey)
                        .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds())
                        .AddClaim("user_id", decoded.UserId)
                        .Encode();
                    break;
                case AuthExchangeType.TOKEN_EXCHANGE:
                    throw new NotImplementedException();
            }
            return gameToken;
        }

        public void UpgradeDatabase()
        {
            DoSingleUpgrade("AddServerPatchTable", new()
            {
                new()
                {
                    query = $"CREATE TABLE server_patch (id {_provider.AutoIncrement}, patch_version STRING, cdn_url STRING);",
                    args = new object[] { }
                },
                new()
                {
                    query = $"INSERT INTO server_patch (patch_version, cdn_url) VALUES ('r1.0.0', 'https://csps-dev-bundles.s3.amazonaws.com');",
                    args = new object[] { }
                }
            });

            DoSingleUpgrade("AddServerConfigTable", new()
            {
                new()
                {
                    query = $"CREATE TABLE server_config (id {_provider.AutoIncrement}, config_name STRING, config_value STRING);",
                    args = new object[] { }
                },
                new()
                {
                    query = $"INSERT INTO server_config (config_name, config_value) VALUES ('auth_url', 'https://fakehive.cspserver.com');",
                    args = new object[] { }
                }
            });
        }

        private void DoSingleUpgrade(string upgradeName, List<AbstractDataProvider.DataQuery> queries)
        {
            var upgradeState = _provider.ExecuteQuery<UpgradeState>($"SELECT * FROM upgrades WHERE upgrade_name = {_provider.Parameter};", upgradeName);
            if (upgradeState.Count != 0)
            {
                Console.WriteLine($"Skipping upgrade {upgradeName} as it has already been applied.");
                return;
            }

            queries.Add(new()
            {
                query = $"INSERT INTO upgrades VALUES ({_provider.Parameter});",
                args = new object[] { upgradeName }
            });
            _provider.ExecuteQueryBatch(queries);
        }

        public string MakeRequestLocal(ChainStrike.RequestType api, string headersJson, string bodyJson)
        {
            return MakeRequestInternal(api, headersJson, bodyJson);
        }

        public string MakeRequestInternal(ChainStrike.RequestType api, string headersJson, string bodyJson)
        {
            string result = "";
            Console.WriteLine($"CSPS backend received packet with API name {api}");

            try
            {
                switch (api)
                {
                    case ChainStrike.RequestType.CheckPatch:
                        result = JsonConvert.SerializeObject(CheckPatch.HandleRequest(AbstractRequest<CheckPatchRequest>.ParseRequestData(headersJson, bodyJson), _provider), serializer);
                        break;
                    case ChainStrike.RequestType.Login:
                        result = JsonConvert.SerializeObject(Login.HandleRequest(AbstractRequest<LoginRequest>.ParseRequestData(headersJson, bodyJson), _provider), serializer);
                        break;
                    case ChainStrike.RequestType.GetAuthServer:
                        result = JsonConvert.SerializeObject(GetAuthServer.HandleRequest(AbstractRequest<GetAuthServerRequest>.ParseRequestData(headersJson, bodyJson), _provider), serializer);
                        break;
                    default:
                        break;
                }
            } catch
            {
                result = JsonConvert.SerializeObject(new AbstractResponse<GenericResponseParams>()
                {
                    ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.SYSTEM_ERROR,
                    Result = new()
                }, serializer);
            }
            
            return result;
        }

        public enum RequestType
        {
            NoneType,
            CheckPatch,
            GetAuthServer,
            Login,
        }
    }
}
