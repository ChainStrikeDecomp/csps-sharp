using CSPS.Data.DBO;
using MiniJSON;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class AbstractRequest<T> where T : GenericRequestParams, new()
    {

        public GenericRequestHeader Headers { get; set; }
        public GenericRequestBody<T> Data { get; set; }
        public GameToken Token { get; set; } = null;

        public AbstractRequest() { }

        private static JsonSerializerSettings serializer = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CustomSnakeCaseStrategy()
            },
            Formatting = Formatting.Indented
        };

        public static AbstractRequest<T> ParseRequestData(string headersJson, string bodyJson)
        {
            return new()
            {
                Headers = JsonConvert.DeserializeObject<GenericRequestHeader>(headersJson, serializer),
                Data = JsonConvert.DeserializeObject<GenericRequestBody<T>>(bodyJson, serializer)
            };
            
        }
    }

    public class GenericRequestHeader
    {
        public string Key { get; set; }
    }

    public class GenericRequestBody<T> where T : GenericRequestParams, new()
    {
        public long ClientTick { get; set; }
        public int UserID { get; set; }
        public string ApiName { get; set; }

        public T Params { get; set; }
    }

    public class GenericRequestParams { }
}