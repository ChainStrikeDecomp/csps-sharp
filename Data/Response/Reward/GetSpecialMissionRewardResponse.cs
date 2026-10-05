using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetSpecialMissionRewardResponse : GenericResponseParams
    {
        public List<RewardItem> RewardItemList { get; set; }
        public SpecialMissionLogObj SpecialMissionLogObj { get; set; }
    }
}