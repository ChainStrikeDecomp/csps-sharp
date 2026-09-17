namespace CSPS.Data.DBO
{
    public class SpecialMissionCompletionInfo
    {
        public long UserId { get; set; }
        public int MissionId { get; set; }
        public int Progress { get; set; }
        public int LastRewardReceived { get; set; } = 0;
    }
}
