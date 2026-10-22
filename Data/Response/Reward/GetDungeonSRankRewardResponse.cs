using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetDungeonSRankRewardResponse : GenericResponseParams
    {
        public List<RewardItem> RewardItemList { get; set; }
    }
}