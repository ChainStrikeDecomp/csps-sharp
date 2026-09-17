using System;
using System.Text.Json;

namespace CSPS.Data.DBO
{
    public class DungeonLimitInfo
    {
        // from Database
        public long UserID { get; set; }
        public int LimitID { get; set; }
        public int PurchaseCount { get; set; }
        public long ResetTime { get; set; }
        // from CSV
        public int LimitCount { get; set; }
    }

    public class ChapterStarRewardInfo
    {
        public long UserID { get; set; }
        public int DungeonChapterID { get; set; }
        public int RankCount { get; set; }
        public int RewardPackageID { get; set; }
        public long InsertTime { get; set; }
    }
}