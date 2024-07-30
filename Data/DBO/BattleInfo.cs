using System;
using System.Text.Json;

namespace CSPS.Data.DBO
{
    public class BattleSeasonInfo
    {
        public int Idx { get; set; }
        public int ID { get; set; } = 2;
        public int Season { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
        public int IsReward { get; set; } = 0;
        public int NextStep { get; set; } = -1;
    }
}