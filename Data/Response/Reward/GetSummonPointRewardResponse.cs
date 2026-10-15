using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetSummonPointRewardResponse : GenericResponseParams
    {
        public RewardItem RewardObj { get; set; }
        public int SummonPoint { get; set; }
    }
}