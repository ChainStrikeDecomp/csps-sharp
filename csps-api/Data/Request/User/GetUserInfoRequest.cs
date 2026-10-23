using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetUserInfoRequest : GenericRequestParams
    {
        public long TargetUserId { get; set; }
    }
}