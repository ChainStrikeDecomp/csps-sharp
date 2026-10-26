using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetDungeonSRankReward : GenericHandler<GetDungeonSRankRewardRequest, GetDungeonSRankRewardResponse>
    {
        public override async Task<AbstractResponse<GetDungeonSRankRewardResponse>> HandleRequest(AbstractRequest<GetDungeonSRankRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetDungeonSRankRewardResponse();
            result.RewardItemList = new();

            var rewardData = CSVManager.SRankRewards[request.Data.Params.Mode];

            // check if the user meets the requirement of S ranks
            var allCleared = (await DungeonManager.GetStageClearListByUserID(request.Token.User_Id, provider))
                .Where(x => x.ClearRank == GameConstants.STAGE_RANK_S)
                // 1 == NormalBattle
                .Count(x => CSVManager.DungeonChapters[CSVManager.DungeonStages[x.StageID].chapterId].type == 1 && CSVManager.DungeonChapters[CSVManager.DungeonStages[x.StageID].chapterId].grade == request.Data.Params.Mode);

            if (allCleared < rewardData.count)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Not enough S-rank clears to claim ({allCleared} / {rewardData.count})."
                };
            }

            // check if already granted
            var ownedRewards = await DungeonManager.GetAcquiredDifficultyRewards(request.Token.User_Id, provider);
            if (ownedRewards.Contains(request.Data.Params.Mode))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You have already received the selected S rank clear reward."
                };
            }

            // get reward
            var rewardDetail = CSVManager.Rewards.Where(x => x.id == rewardData.rewardID).ToList();
            var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
            if (nextReward.value != 0)
            {
                var insertedReward = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                if (insertedReward != null)
                    result.RewardItemList.Add(new()
                    {
                        RewardId = nextReward.id,
                        ItemType = nextReward.type,
                        ItemId = nextReward.output,
                        ItemIndex = -1,
                        RewardItemObjList = insertedReward
                    });
            }

            await DungeonManager.AddDifficultyReward(request.Token.User_Id, request.Data.Params.Mode, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}