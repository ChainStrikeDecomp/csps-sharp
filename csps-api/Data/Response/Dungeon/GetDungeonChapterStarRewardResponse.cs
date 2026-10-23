using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetDungeonChapterStarRewardResponse : GenericResponseParams
    {
        public List<RewardItem> RewardItemList { get; set; }
    }
}