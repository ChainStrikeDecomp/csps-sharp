using CSPS.Data.Request;
using CSPS.Handler;
using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS
{
    public class ChainStrike
    {
        private readonly AbstractDataProvider _provider;

        private string authServerKey = "";

        public ChainStrike(AbstractDataProvider provider)
        {
            _provider = provider;
            _provider.Connect();
            _provider.StartUpgrade();

            UpgradeDatabase();
        }

        public void SetAuthServerKey(string key)
        {
            authServerKey = key;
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

        public Dictionary<string, object> MakeRequest(ChainStrike.RequestType api, Dictionary<string, object> headers, Dictionary<string, object> body)
        {
            var result = new Dictionary<string, object>();
            Console.WriteLine($"CSPS backend received packet with API name {api}");

            switch (api)
            {
                case ChainStrike.RequestType.CheckPatch:
                    result = CheckPatch.HandleRequest(AbstractRequest.ParseRequestData<CheckPatchRequest>(headers, body), _provider).ToObject();
                    break;
                case ChainStrike.RequestType.Login:
                    result = Login.HandleRequest(AbstractRequest.ParseRequestData<LoginRequest>(headers, body), _provider).ToObject();
                    break;
                case ChainStrike.RequestType.GetAuthServer:
                    result = GetAuthServer.HandleRequest(AbstractRequest.ParseRequestData<GetAuthServerRequest>(headers, body), _provider).ToObject();
                    break;
                default:
                    break;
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
