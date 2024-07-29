using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class ServerConfig
    {
        public ServerConfigItem[] ConfigItems { get; set; }
    }

    public class ServerConfigItem
    {
        public string ConfigName { get; set; }
        public string ConfigValue { get; set; }
    }
}