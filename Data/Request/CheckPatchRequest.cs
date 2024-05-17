using System;
using System.Collections.Generic;
using UnityEditor.PackageManager.Requests;

namespace CSPS.Data.Request
{
    public class CheckPatchRequest : AbstractRequest
    {
        public string GameIndex { get; set; }
        public string AppVersion { get; set; }
        public string ServerVersion { get; set; }

        public override void SetSpecificData(Dictionary<string, object> headers, Dictionary<string, object> body)
        {
            if (headers.ContainsKey("game_index"))
            {
                GameIndex = headers["game_index"] as string;
            }

            if (headers.ContainsKey("app_version"))
            {
                AppVersion = headers["app_version"] as string;
            }

            if (headers.ContainsKey("server_version"))
            {
                AppVersion = headers["server_version"] as string;
            }
        }
    }
}