using System.Collections.Generic;

namespace CSPS.Data.Game
{
    public class DungeonStageObj
    {
        public string DungeonUniqueKey { get; set; }
        public int ChapterId { get; set; }
        public int StageId { get; set; }
        public int StageGrade { get; set; }
        public int BestTurnCount { get; set; }
        public int ClearRank { get; set; }
        public int BestClearTime { get; set; }
        public int StartTime { get; set; }
        public int EndTime { get; set; }
    }
}