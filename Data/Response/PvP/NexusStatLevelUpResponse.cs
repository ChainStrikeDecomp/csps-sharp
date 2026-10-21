using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class NexusStatLevelUpResponse : GenericResponseParams
    {
        public CombinedNexusInfo Nexus { get; set; }
    }
}