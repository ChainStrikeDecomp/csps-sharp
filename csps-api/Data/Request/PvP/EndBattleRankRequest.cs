using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class EndBattleRankRequest : GenericRequestParams
    {
        public long DefenseID { get; set; }
        public long WinnerID { get; set; }
        public int OffenseSurviveChar { get; set; }
        public int OffenseCharCnt { get; set; }
        public int DefenseSurviveChar { get; set; }
        public int DefenseCharCnt { get; set; }
        public int IsOffenseNexus { get; set; }
        public int IsDefenseNexus { get; set; }
        public int Giveup { get; set; }
    }
}