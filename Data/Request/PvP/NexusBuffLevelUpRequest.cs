using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class NexusBuffLevelUpRequest : GenericRequestParams
    {
        public int NexusUID { get; set; }
        public int BuffID { get; set; }
    }
}