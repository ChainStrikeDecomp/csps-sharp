namespace CSPS.Data.DBO
{
    public class UserBoostInfo
    {
        public int UserId { get; set; }
        public int BoosterType { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
    }
}