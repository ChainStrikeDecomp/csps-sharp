using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CollectionStoryRewardResponse : GenericResponseParams
    {
        public RewardItem RewardItem { get; set; }
        public CollectionStoryObj CharCollectionStory { get; set; }
    }
}