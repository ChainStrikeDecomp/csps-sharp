using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetHiveAuthServerRequest : GenericRequestParams
    {
        public string ServerType { get; set; }
    }
}