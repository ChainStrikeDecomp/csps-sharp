using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetGuardianMissionReward : GenericHandler<GetGuardianMissionRewardRequest, GetGuardianMissionRewardResponse>
    {
        public override async Task<AbstractResponse<GetGuardianMissionRewardResponse>> HandleRequest(AbstractRequest<GetGuardianMissionRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetGuardianMissionRewardResponse();

            // check if the player has completed the quest.
            var activeMission = await MissionManager.GetActiveGuardianMission(request.Token.User_Id, provider);
            if (activeMission == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "No active guardian mission for player."
                };
            }

            // the active mission ID can be sent for guardian claim.
            if (request.Data.Params.MissionId == activeMission.RewardId)
            {
                var missionDetail = CSVManager.GuardianMissionRewards[activeMission.RewardId];
                if (activeMission.CurrentPoints < missionDetail.rewardPoint)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Mission is not completed yet ({activeMission.CurrentPoints} / {missionDetail.rewardPoint})."
                    };
                }

                await MissionManager.ClaimGuardianMissionTotalReward(activeMission.Id, missionDetail.rewardPoint, provider);

                var rewardDetail = CSVManager.Rewards.Where(x => x.id == missionDetail.rewardID).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                if (rewardData == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Not enough character or equipment slots to receive mission rewards."
                    };
                }
                result.RewardObj = new()
                {
                    RewardId = nextReward.id,
                    ItemType = nextReward.type,
                    ItemId = nextReward.output,
                    ItemIndex = 0,
                    RewardItemObjList = rewardData
                };

                activeMission.CurrentPoints -= missionDetail.rewardPoint;
            }
            else
            {
                var missionDetail = CSVManager.GuardianMissions.FirstOrDefault(x => x.id == request.Data.Params.MissionId && x.setID == activeMission.SetId);
                if (missionDetail == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Mission with ID {request.Data.Params.MissionId} does not exist."
                    };
                }

                var missionProgress = await MissionManager.GetGuardianMissionProgress(activeMission.Id, request.Data.Params.MissionId, activeMission.SetId, missionDetail.openDay, provider);
                if (missionProgress == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Player has not made any progress for this mission."
                    };
                }

                if (missionProgress.RewardReceived)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Player has already claimed mission rewards."
                    };
                }

                if (missionProgress.Progress < missionDetail.conditionValue)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Mission is not completed yet ({missionProgress.Progress} / {missionDetail.conditionValue})."
                    };
                }

                // complete quest
                await MissionManager.CompleteGuardianMission(activeMission.Id, request.Data.Params.MissionId, activeMission.SetId, missionDetail.openDay, missionDetail.rewardPoint, provider);
                activeMission.CurrentPoints += missionDetail.rewardPoint;

                var rewardDetail = CSVManager.Rewards.Where(x => x.id == missionDetail.rewardID).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                if (rewardData == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Not enough character or equipment slots to receive mission rewards."
                    };
                }
                result.RewardObj = new()
                {
                    RewardId = nextReward.id,
                    ItemType = nextReward.type,
                    ItemId = nextReward.output,
                    ItemIndex = 0,
                    RewardItemObjList = rewardData
                };
            }

            var missionRewardDetail = CSVManager.GuardianMissionRewards[activeMission.RewardId];
            var allMissionDetail = CSVManager.GuardianMissions.FindAll(x => x.setID == activeMission.SetId);
            var activeMissions = await MissionManager.GetInProgressGuardianMissions(activeMission.Id, provider);

            result.GuardianMissionInfo = new()
            {
                Point = activeMission.CurrentPoints,
                RewardPoint = missionRewardDetail.rewardPoint,
                IsGuardianReward = activeMission.CurrentPoints >= missionRewardDetail.rewardPoint && !activeMission.RewardReceived,
                GuardianMissionSetId = activeMission.SetId,
                GuardianMissionRewardId = activeMission.RewardId,
                CurrentDay = activeMission.CurrentDay,
                MaxPoint = allMissionDetail.Sum(x => x.rewardPoint),
                RemainTime = activeMission.EndTime,
                MissionList = new()
            };

            foreach (var mission in activeMissions)
            {
                var matchMission = allMissionDetail.Find(x => x.id == mission.MissionId && x.setID == mission.SetId && x.openDay == mission.OpenDay) ?? new();
                result.GuardianMissionInfo.MissionList.Add(new()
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
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}