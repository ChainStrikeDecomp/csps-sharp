using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetBattleInfoResponse : GenericResponseParams
    {
        public UserBattleRankObj MyRank { get; set; }
        public List<BattleDefenseLogObj> BattleDefenseLogList { get; set; }
        public Dictionary<int, BattleData> BattleListData { get; set; }
        public List<TotalBattleStatsObj> BattleStats { get; set; }
        public RewardItem BattleListCompleteReward { get; set; }
        public BattleDailyMissionObj BattleDailyMission { get; set; }
        public BattleRankStatsObj BattleRankStats { get; set; }
    }
}