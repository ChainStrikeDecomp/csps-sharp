using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public abstract class AbstractRequest
    {
        public string Key { get; set; }
        public long ClientTick { get; set; }
        public int UserID { get; set; }

        public string ApiName { get; set; }

        public AbstractRequest() { }

        public static T ParseRequestData<T>(Dictionary<string, object> headers, Dictionary<string, object> body) where T : AbstractRequest, new()
        {
            var request = new T();

            if (headers.ContainsKey("key"))
            {
                request.Key = headers["key"] as string;
            }

            if (body.ContainsKey("client_tick"))
            {
                request.ClientTick = Convert.ToInt64(body["client_tick"]);
            }

            if (body.ContainsKey("user_id"))
            {
                request.UserID = Convert.ToInt32(body["user_id"]);
            }

            if (body.ContainsKey("api_name"))
            {
                request.ApiName = body["api_name"] as string;
            }

            Console.WriteLine($"Parsing packet for user {request.UserID} with request type {typeof(T)}");

            request.SetSpecificData(headers, body);

            return request;
        }

        public abstract void SetSpecificData(Dictionary<string, object> headers, Dictionary<string, object> body);
    }
}