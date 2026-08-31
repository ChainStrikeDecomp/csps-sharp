using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetGuardianMissionInfo : GenericHandler<GetGuardianMissionInfoRequest, GetGuardianMissionInfoResponse>
    {
        public override AbstractResponse<GetGuardianMissionInfoResponse> HandleRequest(AbstractRequest<GetGuardianMissionInfoRequest> request, AbstractDataProvider provider)
        {
            // the exact behaviour of this endpoint isn't clear and might need to be reverse-engineered from the client-side code.
            // from network dumps it seems like the server would select a reward from `guardian_mission_reward.txt`, which would give the reward ID and reward point components.
            // the server would also select a set ID from `guardian_mission.txt` which specifies the missions which are available to give this reward. (set ID seems to be random?)

            // the list of missions tracked by the server (and returned in this response) only shows missions the player has progressed (including both completed and incomplete),
            // anything with 0 points would not show up (implying they get inserted as they are progressed?)
            // reward_id in the list is 0 unless the reward has been received.

            // 'is_guardian_reward' is 'mCanReward' in the client side. probably just an indicator of whether the reward has been reached and received.

            var currentMission = MissionManager.GetActiveGuardianMission(request.Token.User_Id, provider);
            var rewardDetail = CSVManager.GuardianMissionRewards[currentMission.RewardId];
            var missionDetail = CSVManager.GuardianMissions.FindAll(x => x.setID == currentMission.SetId);

            var activeMissions = MissionManager.GetInProgressGuardianMissions(currentMission.Id, provider);

            var response = new GetGuardianMissionInfoResponse()
            {
                Point = currentMission.CurrentPoints,
                RewardPoint = rewardDetail.rewardPoint,
                IsGuardianReward = currentMission.CurrentPoints >= rewardDetail.rewardPoint && !currentMission.RewardReceived,
                GuardianMissionSetId = currentMission.SetId,
                GuardianMissionRewardId = currentMission.RewardId,
                CurrentDay = 1,
                MaxPoint = missionDetail.Sum(x => x.rewardPoint),
                RemainTime = currentMission.EndTime - CSPSUtil.GetTimestamp(),
                MissionList = new()
            };

            foreach(var mission in activeMissions)
            {
                var matchMission = missionDetail.Find(x => x.id == mission.MissionId && x.setID == mission.SetId && x.groupID == mission.GroupId) ?? new();
                response.MissionList.Add(new()
                {
                    Id = mission.MissionId,
                    SetId = mission.SetId,
                    GroupId = mission.GroupId,
                    ConditionValue = mission.Progress,
                    RewardId = mission.Progress >= matchMission.conditionValue && !mission.RewardReceived ? matchMission.rewardID : 0,
                    Point = matchMission.rewardPoint
                });
            }

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = response
            };
        }
    }
}