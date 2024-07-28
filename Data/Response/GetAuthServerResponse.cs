using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetAuthServerResponse : AbstractResponse
    {
        public string AuthURL { get; set; }

        public override Dictionary<string, object> SpecificToObject()
        {
            return new()
            {
                {
                    "auth_url", AuthURL
                }
            };
        }
    }
}