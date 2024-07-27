using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class LoginRequest : AbstractRequest
    {
        public string GameIndex { get; set; }
        public string AppVersion { get; set; }
        public string ServerVersion { get; set; }

        public override void SetSpecificData(Dictionary<string, object> headers, Dictionary<string, object> body)
        {
            
        }
    }
}