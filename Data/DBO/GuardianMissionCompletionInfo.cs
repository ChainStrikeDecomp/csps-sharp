namespace CSPS.Data.DBO
{
    public class GuardianMissionCompletionInfo
    {
        public int Id { get; set; }
        public int MissionId { get; set; }
        public int SetId { get; set; }
        public int GroupId { get; set; }
        public int Progress { get; set; }
        public bool RewardReceived { get; set; } = false;
        public long UpdateTime { get; set; }
    }
}
