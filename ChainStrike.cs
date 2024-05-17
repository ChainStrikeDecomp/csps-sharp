using CSPS.Data.Request;
using CSPS.Handler;
using System;
using System.Collections.Generic;

namespace CSPS
{
    public class ChainStrike
    {
        private readonly AbstractDataProvider _provider;

        public ChainStrike(AbstractDataProvider provider)
        {
            _provider = provider;
            _provider.Connect();
            RunDatabaseUpgrades();
        }

        public void RunDatabaseUpgrades()
        {
            // TODO: create/update DB state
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
                default:
                    break;
            }
            
            return result;
        }

        public enum RequestType
        {
            NoneType,
            CheckPatch,
        }
    }
}
