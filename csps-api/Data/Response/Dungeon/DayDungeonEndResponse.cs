using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class DayDungeonEndResponse : GenericResponseParams
    {
        public DungeonEnterLimitLogObj DungeonEnterLimitLogObj { get; set; }
        public int StoryRemainReward { get; set; }
        public List<GmsHotTimeEventObj> GmsHotTimeEventList { get; set; }
        public List<UserBoosterObj> BoosterList { get; set; }
        public int DungeonClearRank { get; set; }
        public DungeonStageObj DungeonStageInfo { get; set; }
        public List<CharacterObj> StageCharList { get; set; }
        public int EventGoodsType { get; set; }
        public List<RewardItem> AdditionalRewardList { get; set; }
        public RewardItem sRankRewardItem { get; set; }
        public RewardItem FirstClearReward { get; set; }
        public List<RewardItem> DailyMissionRewardList { get; set; }
        public List<RewardItem> RewardItemList { get; set; }
        public int UserExp { get; set; }
        public int UserLevel { get; set; }
    }
}