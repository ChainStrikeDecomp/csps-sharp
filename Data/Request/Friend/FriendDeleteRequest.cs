using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class FriendDeleteRequest : GenericRequestParams
    {
        public List<long> TargetUserIdList { get; set; }
        public int Type { get; set; }
    }
}