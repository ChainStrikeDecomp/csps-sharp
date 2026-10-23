using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class ConnectUnityRequest : GenericRequestParams
    {
        public string AccessToken { get; set; }
    }
}