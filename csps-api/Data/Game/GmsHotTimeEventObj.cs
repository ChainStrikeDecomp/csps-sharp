using System.Collections.Generic;

namespace CSPS.Data.Game
{
    public class GmsHotTimeEventObj
    {
        public long Idx { get; set; }
        public int DungeonChapterType { get; set; }
        public int EventType { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
    }
}