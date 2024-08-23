using CSPS.Data.DBO;

namespace CSPS.Data.Response
{
    public class GetChatServerInfoResponse : GenericResponseParams
    {
        public int Result { get; set; }
        public string ChatServerURL { get; set; }
        public string ChatServerIP { get; set; }
        public string ChatServerPort { get; set; }
        public int GameServerID { get; set; }
        public string GameServerName { get; set; }
        public string LoginKey { get; set; }
        public int RemainSec { get; set; }
        public string Message { get; set; }
    }
}