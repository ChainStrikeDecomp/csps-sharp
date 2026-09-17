using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class FriendRequestSendRequest : GenericRequestParams
    {
        public long TargetUserId { get; set; }
        public string TargetNickname { get; set; }
    }
}