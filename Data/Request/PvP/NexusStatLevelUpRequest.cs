using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class NexusStatLevelUpRequest : GenericRequestParams
    {
        public int NexusUID { get; set; }
        public int StatType { get; set; }
    }
}