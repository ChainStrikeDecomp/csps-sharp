using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class ServerConfig
    {
        public ServerConfigItem[] config_items { get; set; }
    }

    public class ServerConfigItem
    {
        public string config_name { get; set; }
        public string config_value { get; set; }
    }
}