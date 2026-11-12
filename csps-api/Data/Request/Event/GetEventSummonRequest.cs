using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetEventSummonRequest : GenericRequestParams
    {
        public int EventID { get; set; }
        public int DataID { get; set; }
    }
}