using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetSpecialMissionReward : GenericHandler<GetSpecialMissionRewardRequest, GetSpecialMissionRewardResponse>
    {
        public override async Task<AbstractResponse<GetSpecialMissionRewardResponse>> HandleRequest(AbstractRequest<GetSpecialMissionRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetSpecialMissionRewardResponse();

            var missionDetail = CSVManager.SpecialMissions.FirstOrDefault(x => x.id == request.Data.Params.MissionId && x.clearValue == request.Data.Params.ClearValue);
            if (missionDetail == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Mission does not exist."
                };
            }

            var completions = await MissionManager.GetCompletedSpecialMissions(request.Token.User_Id, provider);
            if (completions.Any(x => x.MissionId == request.Data.Params.MissionId && x.ClearValue == request.Data.Params.ClearValue))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Player has already completed this mission."
                };
            }

            // TODO: check they can claim! the info to check progress/completion is not encoded in tables.
            /*
            var progress = await MissionManager.GetRewardReadySpecialMissions(request.Token.User_Id, provider);
            if (!progress.Any(x => x.MissionId == request.Data.Params.MissionId && x.Progress == request.Data.Params.ClearValue))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Player progress for mission is not consistent."
                };
            }
            */

            var rewardDetail = CSVManager.Rewards.Where(x => x.id == missionDetail.rewardId).ToList();
            var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
            var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
            if (rewardData == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Not enough character or equipment slots to receive quest rewards."
                };
            }
            result.RewardItemList = new();
            result.RewardItemList.Add(new()
            {
                RewardId = nextReward.id,
                ItemType = nextReward.type,
                ItemId = nextReward.output,
                ItemIndex = 0,
                RewardItemObjList = rewardData
            });

            await MissionManager.CompleteSpecialMission(request.Token.User_Id, request.Data.Params.MissionId, request.Data.Params.ClearValue, provider);
            result.SpecialMissionLogObj = new()
            {
                MissionId = request.Data.Params.MissionId,
                ClearValue = request.Data.Params.ClearValue,
                RewardId = nextReward.id
            };

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}