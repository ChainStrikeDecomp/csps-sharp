using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetRefreshSpecialMissionInfo : GenericHandler<SetRefreshSpecialMissionInfoRequest, SetRefreshSpecialMissionInfoResponse>
    {
        public override AbstractResponse<SetRefreshSpecialMissionInfoResponse> HandleRequest(AbstractRequest<SetRefreshSpecialMissionInfoRequest> request, AbstractDataProvider provider)
        {
            // similar to guardian missions this appears to be an in-progress/completion tracker. we don't need to pre-populate.
            var specialMissionCompletions = MissionManager.GetInProgressSpecialMissions(request.Token.User_Id, provider);

            var response = new SetRefreshSpecialMissionInfoResponse()
            {
                SpecialMissionLogList = new()
            };

            foreach(var mission in specialMissionCompletions)
            {
                var missionData = CSVManager.SpecialMissions.FindAll(x => x.id == mission.MissionId);
                var completedMissionData = CSVManager.SpecialMissions.FindAll(x => x.id == mission.MissionId && x.clearValue <= mission.Progress && x.clearValue >= mission.LastRewardReceived);
                response.SpecialMissionLogList.Add(new()
                {
                    MissionId = mission.MissionId,
                    RewardId = completedMissionData.Count > 0 ? completedMissionData[0].rewardId : 0,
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