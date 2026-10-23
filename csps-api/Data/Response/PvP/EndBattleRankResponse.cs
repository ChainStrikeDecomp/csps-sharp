using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class EndBattleRankResponse : GenericResponseParams
    {
        public int MyScore { get; set; }
        public int BattleUserScore { get; set; }
        public int MyRank { get; set; }
        public int WinScore { get; set; }
        public int LoseScore { get; set; }
        public int Successive { get; set; }
        public List<RewardItem> BattleDailyRewardList { get; set; }
        public BattleDailyMissionObj BattleDailyMissionObj { get; set; }
    }
}