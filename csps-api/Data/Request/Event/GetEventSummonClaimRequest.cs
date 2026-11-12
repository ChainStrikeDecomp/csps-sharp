using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetEventSummonClaimRequest : GenericRequestParams
    {
        public int EventID { get; set; }
        public int DataID { get; set; }
        public int Slot { get; set; }
    }
}