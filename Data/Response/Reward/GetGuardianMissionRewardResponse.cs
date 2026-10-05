using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetGuardianMissionRewardResponse : GenericResponseParams
    {
        public RewardItem RewardObj { get; set; }
        public GuardianMissionInfoObj GuardianMissionInfo { get; set; }
    }
}