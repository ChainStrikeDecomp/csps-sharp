using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetCharSummonResponse : GenericResponseParams
    {
        public int FreeSummonCheck { get; set; }
        public long FreeSummonTime { get; set; }
        public List<RewardItem> RewardList { get; set; }
        public int StoryRemainReward { get; set; }
        public int SummonPoint { get; set; }
    }
}