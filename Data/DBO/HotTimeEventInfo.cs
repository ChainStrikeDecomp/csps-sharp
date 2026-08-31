using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO
{
    public class HotTimeEventInfo
    {
        public int Id { get; set; }
        public int ChapterType { get; set; }
        public int EventType { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
    }
}
