using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetEventRewardRequest : GenericRequestParams
    {
        public int EventID { get; set; }
        public int ClaimID { get; set; }
    }
}