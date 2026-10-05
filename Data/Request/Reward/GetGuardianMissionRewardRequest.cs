using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetGuardianMissionRewardRequest : GenericRequestParams
    {
        public int MissionId { get; set; }
    }
}