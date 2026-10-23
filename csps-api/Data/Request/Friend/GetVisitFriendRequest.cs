using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetVisitFriendRequest : GenericRequestParams
    {
        public long VisitUserId { get; set; }
    }
}