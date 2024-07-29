using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetAuthServerResponse : GenericResponseParams
    {
        public string AuthURL { get; set; }
    }
}