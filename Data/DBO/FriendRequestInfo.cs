using System;
using System.Text.Json;

namespace CSPS.Data.DBO
{
    public class FriendRequestInfo
    {
        public int Id { get; set; }
        public long SenderId { get; set; }
        public long ReceiverId { get; set; }
        public bool IsAccepted { get; set; }
    }
}