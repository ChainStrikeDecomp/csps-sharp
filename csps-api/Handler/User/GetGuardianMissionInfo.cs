using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetGuardianMissionInfo : GenericHandler<GetGuardianMissionInfoRequest, GetGuardianMissionInfoResponse>
    {
        public override async Task<AbstractResponse<GetGuardianMissionInfoResponse>> HandleRequest(AbstractRequest<GetGuardianMissionInfoRequest> request, AbstractDataProvider provider)
        {
            // the exact behaviour of this endpoint isn't clear and might need to be reverse-engineered from the client-side code.
            // from network dumps it seems like the server would select a reward from `guardian_mission_reward.txt`, which would give the reward ID and reward point components.
            // the server would also select a set ID from `guardian_mission.txt` which specifies the missions which are available to give this reward. (set ID seems to be random?)

            // the list of missions tracked by the server (and returned in this response) only shows missions the player has progressed (including both completed and incomplete),
            // anything with 0 points would not show up (implying they get inserted as they are progressed?)
            // reward_id in the list is 0 unless the reward has been received.

            // 'is_guardian_reward' is 'mCanReward' in the client side. probably just an indicator of whether the reward has been reached and received.

            var currentMission = await MissionManager.GetActiveGuardianMission(request.Token.User_Id, provider);
            if (currentMission == null)
            {
                currentMission = new()
                {
                    Id = -1,
                    UpdateTime = 0,
                    CurrentDay = 7
                };
            }

            // progress mission day.
            if (currentMission.UpdateTime < CSPSUtil.GetMidnightTimestamp())
            {
                if (currentMission.CurrentDay < 7)
                {
                    await MissionManager.SetGuardianMissionDay(currentMission.Id, currentMission.CurrentDay + 1, provider);
                }
                else
                {
                    var missionCount = CSVManager.GuardianMissionRewards.Count;
                    var nextMissionId = CSPSUtil.GetRandomItem(CSVManager.GuardianMissionRewards.Values, x => 1).id;
                    var nextSetId = CSPSUtil.GetRandomItem(CSVManager.GuardianMissions, x => 1).setID;

                    var timestamp = CSPSUtil.GetTimestamp(CSPSUtil.GetMidnight().AddDays(7));

                    await MissionManager.EndDateGuardianMission(currentMission.Id, provider);
                    await MissionManager.CreateGuardianMission(request.Token.User_Id, nextMissionId, nextSetId, CSPSUtil.GetMidnightTimestamp(), timestamp, provider);
                    currentMission = await MissionManager.GetActiveGuardianMission(request.Token.User_Id, provider);
                }
            }

            var rewardDetail = CSVManager.GuardianMissionRewards[currentMission.RewardId];
            var missionDetail = CSVManager.GuardianMissions.FindAll(x => x.setID == currentMission.SetId);

            var activeMissions = await MissionManager.GetInProgressGuardianMissions(currentMission.Id, provider);

            var response = new GetGuardianMissionInfoResponse()
            {
                Point = currentMission.CurrentPoints,
                RewardPoint = rewardDetail.rewardPoint,
                IsGuardianReward = currentMission.CurrentPoints >= rewardDetail.rewardPoint && !currentMission.RewardReceived,
                GuardianMissionSetId = currentMission.SetId,
                GuardianMissionRewardId = currentMission.RewardId,
                CurrentDay = currentMission.CurrentDay,
                MaxPoint = missionDetail.Sum(x => x.rewardPoint),
                RemainTime = currentMission.EndTime,
                MissionList = new()
            };

            foreach(var mission in activeMissions)
            {
                var matchMission = missionDetail.Find(x => x.id == mission.MissionId && x.setID == mission.SetId && x.openDay == mission.OpenDay) ?? new();
                response.MissionList.Add(new()
                {
                    Id = mission.MissionId,
                    SetId = mission.SetId,
                    GroupId = mission.OpenDay,
                    ConditionValue = mission.Progress,
                    RewardId = mission.Progress >= matchMission.conditionValue && !mission.RewardReceived ? 0 : matchMission.rewardID,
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