using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetDungeonChapterStarReward : GenericHandler<GetDungeonChapterStarRewardRequest, GetDungeonChapterStarRewardResponse>
    {
        public override async Task<AbstractResponse<GetDungeonChapterStarRewardResponse>> HandleRequest(AbstractRequest<GetDungeonChapterStarRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetDungeonChapterStarRewardResponse();
            result.RewardItemList = new();

            // check if the user meets the requirement of S ranks
            var allCleared = (await DungeonManager.GetStageClearListByUserID(request.Token.User_Id, provider))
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
            var ownedRewards = await DungeonManager.GetChapterStarRewards(request.Token.User_Id, provider);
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

            var chosenPackageId = CSVManager.DungeonChapters[request.Data.Params.ChapterId].starRewards[request.Data.Params.ClearRankCount];
            var packageData = CSVManager.Packages.Where(x => x.id == chosenPackageId);
            foreach (var reward in packageData)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == reward.rewardId).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                var tempReward = nextReward.GetQuantity(reward.quantity);
                if (tempReward.value != 0)
                {
                    var insertedReward = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                    if (insertedReward != null)
                        result.RewardItemList.Add(new()
                        {
                            RewardId = tempReward.id,
                            ItemType = tempReward.type,
                            ItemId = tempReward.output,
                            ItemIndex = -1,
                            RewardItemObjList = insertedReward
                        });
                }
            }

            await DungeonManager.AddChapterStarReward(request.Token.User_Id, request.Data.Params.ChapterId, request.Data.Params.ClearRankCount, provider);

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = result
            };
        }
    }
}