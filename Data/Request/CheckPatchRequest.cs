using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CheckPatchRequest : GenericRequestParams
    {
        public string GameIndex { get; set; }
        public string AppVersion { get; set; }
        public string ServerVersion { get; set; }
    }
}