using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetHiveAuthServerResponse : GenericResponseParams
    {
        public string AuthServer { get; set; }
    }
}