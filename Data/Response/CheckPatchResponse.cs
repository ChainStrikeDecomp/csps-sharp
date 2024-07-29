using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CheckPatchResponse : GenericResponseParams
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
    }
}