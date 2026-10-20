using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetBattleRankInfoResponse : GenericResponseParams
    {
        public List<BattleRankObj> BattleTopRankList { get; set; }
        public List<BattleRankObj> BattleGradeRankList { get; set; }
        public List<BattleRankObj> BattleFriendRankList { get; set; }
        public List<BattleRankObj> BattleGuildRankList { get; set; }
        public UserBattleRankObj MyRank { get; set; }
        public List<BattleDefenseLogObj> BattleDefenseLogList { get; set; }
        public Dictionary<int, BattleData> BattleListData { get; set; }
        public List<TotalBattleStatsObj> BattleStats { get; set; }
        public RewardItem BattleListCompleteReward { get; set; }
        public BattleDailyMissionObj BattleDailyMission { get; set; }
        public BattleRankStatsObj BattleRankStats { get; set; }
    }
}