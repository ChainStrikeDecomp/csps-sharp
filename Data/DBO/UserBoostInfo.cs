namespace CSPS.Data.DBO
{
    public class UserBoostInfo
    {
        public long UserId { get; set; }
        public int BoosterType { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
    }
}