namespace CSPS.Data.DBO
{
    public class GuardianMissionInfo
    {
        public int Id { get; set; }
        public long UserId { get; set; }
        public int RewardId { get; set; }
        public int SetId { get; set; }
        public long StartTime { get; set; }
        public long EndTime { get; set; }
        public int CurrentPoints { get; set; } = 0;
        public bool RewardReceived { get; set; } = false;
    }
}
