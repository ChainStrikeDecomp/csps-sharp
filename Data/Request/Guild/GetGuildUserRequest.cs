using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetGuildUserRequest : GenericRequestParams
    {
        public long TargetUserId { get; set; }
    }
}