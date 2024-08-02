using CSPS.Data.DBO;

namespace CSPS.Data.Response
{
    public class GetChatServerInfoResponse : GenericResponseParams
    {
        public ChatServerAccessInfo Result { get; set; }
    }
}