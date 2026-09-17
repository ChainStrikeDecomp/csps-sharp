namespace CSPS.Data.DBO
{
    public class AttendanceInfo
    {
        public long UserId { get; set; }
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public long StartTime { get; set; }
        public bool RewardReceived { get; set; }
    }
}