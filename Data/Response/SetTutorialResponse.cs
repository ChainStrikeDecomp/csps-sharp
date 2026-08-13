using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetTutorialResponse : GenericResponseParams
    {
        public RewardItem RewardItem { get; set; }
        public int StoryRemainReward { get; set; }
    }
}