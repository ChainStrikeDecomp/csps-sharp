namespace CSPS.Data.DBO
{
    public class StageClearInfo
    {
        public int UserID { get; set; }
        public int StageID { get; set; }
        public int StageGrade { get; set; }
        public int ChapterID { get; set; }
        public int BestTurnCount { get; set; }
        public int BestClearTime { get; set; }
        public int ClearRank { get; set; }
        public int RankRewardItemID { get; set; }
        public int FirstClearReward { get; set; }
        public string DungeonUniqueKey { get; set; }
    }

    public class StageProgressInfo
    {
        public string DungeonUniqueKey { get; set; }
        public int UserID { get; set; }
        public int StageID { get; set; }
        public int ContinueCount { get; set; }
        public int UseFriendChar { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; } = 0;
    }

    public class CombinedStageClearInfo
    {
        public int UserID { get; set; }
        public int StageID { get; set; }
        public int StageGrade { get; set; }
        public int ChapterID { get; set; }
        public int BestTurnCount { get; set; }
        public int BestClearTime { get; set; }
        public int ClearRank { get; set; }
        public int RankRewardItemID { get; set; }
        public int FirstClearReward { get; set; }
        public string DungeonUniqueKey { get; set; }
        public int ContinueCount { get; set; }
        public int UseFriendChar { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
    }
}