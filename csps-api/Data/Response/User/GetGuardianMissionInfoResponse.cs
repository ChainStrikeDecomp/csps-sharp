using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetGuardianMissionInfoResponse : GenericResponseParams
    {
        public int Point { get; set; }
        public int RewardPoint { get; set; }
        public bool IsGuardianReward { get; set; }
        public int GuardianMissionSetId { get; set; }
        public int GuardianMissionRewardId { get; set; }
        public int CurrentDay { get; set; }
        public int MaxPoint { get; set; }
        public long RemainTime { get; set; }
        public List<GuardianMissionList> MissionList { get; set; }
    }

    public class GuardianMissionList
    {
        public int Id { get; set; }
        public int SetId { get; set; }
        public int GroupId { get; set; }
        public int ConditionValue { get; set; }
        public int RewardId { get; set; }
        public int Point { get; set; }
    }
}