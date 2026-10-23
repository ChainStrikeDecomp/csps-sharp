using CSPS.Data.DBO;

namespace CSPS.Data.Response
{
    public class GetChatServerInfoResponse : GenericResponseParams
    {
        public int Result { get; set; }
        public string ServerDNS { get; set; }
        public string ServerIP { get; set; }
        public string ServerPort { get; set; }
        public int GameServerID { get; set; }
        public string GameServerName { get; set; }
        public string LoginKey { get; set; }
        public int RemainSec { get; set; }
        public string Message { get; set; }
    }
}