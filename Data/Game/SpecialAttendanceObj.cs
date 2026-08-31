using System.Collections.Generic;

namespace CSPS.Data.Game
{
    public class SpecialAttendanceObj
    {
        public int TypeId { get; set; }
        public int AttendanceDay { get; set; }
        public long AttendanceTime { get; set; }
        public int RewardId { get; set; }
        public long UpdateTime { get; set; }
    }
}