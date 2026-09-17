namespace CSPS.Data.DBO
{
    public class SpecialAttendanceInfo
    {
        public long UserId { get; set; }
        public int AttendanceDay { get; set; }
        public int TypeId { get; set; }
        public long StartTime { get; set; }
        public int RewardId { get; set; }
        public bool RewardReceived { get; set; }
        public long UpdateTime { get; set; }
    }
}