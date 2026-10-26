using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetSummonPointReward : GenericHandler<GetSummonPointRewardRequest, GetSummonPointRewardResponse>
    {
        public override async Task<AbstractResponse<GetSummonPointRewardResponse>> HandleRequest(AbstractRequest<GetSummonPointRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetSummonPointRewardResponse();

            var summonPoints = (await UserManager.GetSummonPointsByUserID(request.Token.User_Id, provider)).SummonPoint;
            var maxPoints = CSVManager.GameData[(GameConstants.GAME_DATA_SUMMON_POINT_TOTAL, 0)].value01;
            if (summonPoints < maxPoints)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Not enough summon points ({summonPoints} / {maxPoints})."
                };
            }

            var pointsReward = CSVManager.GameData[(GameConstants.GAME_DATA_SUMMON_POINT_REWARD, 0)].value01;
            var rewardDetail = CSVManager.Rewards.Where(x => x.id == pointsReward).ToList();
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

            await UserManager.SetSummonPoints(request.Token.User_Id, 0, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}