using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetDungeonChapterStarReward : GenericHandler<GetDungeonChapterStarRewardRequest, GetDungeonChapterStarRewardResponse>
    {
        public override AbstractResponse<GetDungeonChapterStarRewardResponse> HandleRequest(AbstractRequest<GetDungeonChapterStarRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetDungeonChapterStarRewardResponse();
            result.RewardItemList = new();

            // check if the user meets the requirement of S ranks
            var allCleared = DungeonManager.GetStageClearListByUserID(request.Token.User_Id, provider)
                .Where(x => x.ClearRank == GameConstants.STAGE_RANK_S)
                .Where(x => CSVManager.DungeonStages[x.StageID].chapterId == request.Data.Params.ChapterId);

            if (allCleared.Count() < request.Data.Params.ClearRankCount)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You have not completed enough stages with S rank to claim this reward ({allCleared.Count()} / {request.Data.Params.ClearRankCount})."
                };
            }

            // check if already granted
            var ownedRewards = DungeonManager.GetChapterStarRewards(request.Token.User_Id, provider);
            if (ownedRewards.Any(x => x.RankCount == request.Data.Params.ClearRankCount && x.DungeonChapterID == request.Data.Params.ChapterId))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You have already received the selected S rank clear reward."
                };
            }

            // get reward
            var clearRewards = CSVManager.DungeonChapters[request.Data.Params.ChapterId].starRewards;
            if (!clearRewards.ContainsKey(request.Data.Params.ClearRankCount))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"The server does not have any data for the provided clear count."
                };
            }

            var chosenRewardId = CSVManager.DungeonChapters[request.Data.Params.ChapterId].starRewards[request.Data.Params.ClearRankCount];
            var rewardDetail = CSVManager.Rewards.Where(x => x.id == chosenRewardId).ToList();
            var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
            if (nextReward.value != 0)
            {
                var rewardData = UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                if (rewardData != null)
                    result.RewardItemList.Add(new()
                    {
                        RewardId = 0,
                        ItemType = nextReward.type,
                        ItemId = 0,
                        ItemIndex = -1,
                        RewardItemObjList = rewardData
                    });
            }

            DungeonManager.AddChapterStarReward(request.Token.User_Id, request.Data.Params.ChapterId, request.Data.Params.ClearRankCount, provider);

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = result
            };
        }
    }
}