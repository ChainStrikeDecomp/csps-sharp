using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class FriendshipPointSendRequest : GenericRequestParams
    {
        public List<long> FriendUserIdList { get; set; }
    }
}