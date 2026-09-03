using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class StartDungeonResponse : GenericResponseParams
    {
        public string DungeonUniqueKey { get; set; }
        public int ChapterId { get; set; }
        public int StageId { get; set; }
        public int StageGrade { get; set; }
        public int BestTurnCount { get; set; }
        public int ClearRank { get; set; }
        public int BestClearTime { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
    }
}