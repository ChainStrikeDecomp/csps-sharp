using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Linq;

namespace CSPS.Handler
{
    public class GetCharSummon : GenericHandler<GetCharSummonRequest, GetCharSummonResponse>
    {
        public override AbstractResponse<GetCharSummonResponse> HandleRequest(AbstractRequest<GetCharSummonRequest> request, AbstractDataProvider provider)
        {
            var result = new GetCharSummonResponse();

            // check the summon data
            var summonData = CSVManager.SummonData.Where(x => x.id == request.Data.Params.SummonId).ToList();
            if (summonData.Count == 0)
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                };
            }

            // select a result from the summon data
            var selectedSummonData = CSPSUtil.GetRandomItem(summonData, x => x.weight);

            // check the result to see if enough tickets and gold are owned
            var gold = ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (gold < selectedSummonData.goldPrice)
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.USER_DATA_NOT_EXIST
                };
            }

            var totalTicket = ItemManager.GetGoodsCountByType(request.Token.User_Id, selectedSummonData.tokenType, provider);
            if (selectedSummonData.tokenType == ItemConstants.GOODS_ELYON) totalTicket = ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
            if (totalTicket < selectedSummonData.tokenPrice)
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.USER_DATA_NOT_EXIST
                };
            }

            // claim goods from the user
            if (selectedSummonData.tokenType == ItemConstants.GOODS_ELYON)
            {
                ItemManager.SubtractTotalElyon(request.Token.User_Id, selectedSummonData.tokenPrice, provider);
            }
            else
            {
                ItemManager.UpdateGoods(request.Token.User_Id, selectedSummonData.tokenType, -selectedSummonData.tokenPrice, provider);
            }
            ItemManager.SubtractTotalGold(request.Token.User_Id, selectedSummonData.goldPrice, provider);

            // grant summon points
            UserManager.AddSummonPoints(request.Token.User_Id, selectedSummonData.gainPoints, provider);

            result.RewardList = new();
            var totalCount = selectedSummonData.repeatCount;
            while (totalCount-- > 0)
            {
                selectedSummonData = CSPSUtil.GetRandomItem(summonData, x => x.weight);
                var possibleRewards = CSVManager.Rewards.Where(x => x.id == selectedSummonData.rewardList);
                var selectedReward = CSPSUtil.GetRandomItem(possibleRewards, x => x.weight);
                var rewardData = UserManager.GrantReward(request.Token.User_Id, selectedReward, provider);
                result.RewardList.Add(new()
                {
                    RewardId = selectedSummonData.rewardList,
                    ItemType = ItemConstants.GOODS_CHAR,
                    ItemId = selectedReward.output,
                    ItemIndex = 0,
                    RewardItemObjList = rewardData
                });
            }

            var summonPoints = UserManager.GetSummonPointsByUserID(request.Token.User_Id, provider);
            var freeSummonReady = CSPSUtil.GetTimestamp() >= summonPoints.FreeSummonTime;
            result.FreeSummonCheck = freeSummonReady ? 1 : 0;
            result.FreeSummonTime = summonPoints.FreeSummonTime;
            result.SummonPoint = summonPoints.SummonPoint;

            result.StoryRemainReward = 0;

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}