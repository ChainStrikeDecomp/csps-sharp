using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class FriendRequestAcceptRequest : GenericRequestParams
    {
        public long TargetUserId { get; set; }
    }
}