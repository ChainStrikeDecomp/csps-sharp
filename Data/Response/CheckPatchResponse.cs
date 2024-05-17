using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CheckPatchResponse : AbstractResponse
    {
        public string PatchVersion { get; set; }
        public string CdnUrl { get; set; }
        public Dictionary<string, FunctionControl> ControlList { get; set; } = new();

        public struct FunctionControl
        {
            public List<int> Device;
            public List<int> ControlInt;
            public List<string> ControlString;
            public string Id;
        }

        public override Dictionary<string, object> SpecificToObject()
        {
            return new()
            {
                {
                    "patch_version", PatchVersion
                },
                {
                    "cdn_url", CdnUrl
                },
                {
                    "control_list", ConvertControlList()
                }
            };
        }

        public Dictionary<string, object> ConvertControlList()
        {
            var result = new Dictionary<string, object>();

            foreach (var control in ControlList)
            {
                result[control.Key] = new Dictionary<string, object>()
                {
                    {
                        "device", control.Value.Device
                    },
                    {
                        "control_int", control.Value.ControlInt
                    },
                    {
                        "control_string", control.Value.ControlString
                    },
                    {
                        "id", control.Value.Id
                    }
                };
            }

            return result;
        }
    }
}