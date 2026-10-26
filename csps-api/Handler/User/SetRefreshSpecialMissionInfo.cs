using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetRefreshSpecialMissionInfo : GenericHandler<SetRefreshSpecialMissionInfoRequest, SetRefreshSpecialMissionInfoResponse>
    {
        public override async Task<AbstractResponse<SetRefreshSpecialMissionInfoResponse>> HandleRequest(AbstractRequest<SetRefreshSpecialMissionInfoRequest> request, AbstractDataProvider provider)
        {
            // similar to guardian missions this appears to be an in-progress/completion tracker. we don't need to pre-populate.
            var specialMissionCompletions = await MissionManager.GetCompletedSpecialMissions(request.Token.User_Id, provider);

            var response = new SetRefreshSpecialMissionInfoResponse()
            {
                SpecialMissionLogList = new()
            };

            foreach(var mission in specialMissionCompletions)
            {
                var completedMissionData = CSVManager.SpecialMissions.FirstOrDefault(x => x.id == mission.MissionId && x.clearValue == mission.ClearValue);
                response.SpecialMissionLogList.Add(new()
                {
                    MissionId = mission.MissionId,
                    RewardId = completedMissionData.rewardId,
                    ClearValue = mission.ClearValue
                });
            }

            var specialMissionProgress = await MissionManager.GetRewardReadySpecialMissions(request.Token.User_Id, provider);
            foreach (var mission in specialMissionProgress)
            {
                response.SpecialMissionLogList.Add(new()
                {
                    MissionId = mission.MissionId,
                    RewardId = 0,
                    ClearValue = mission.Progress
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