using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetSpecialMissionRewardRequest : GenericRequestParams
    {
        public int MissionId { get; set; }
        public int ClearValue { get; set; }
    }
}