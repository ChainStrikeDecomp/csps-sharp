using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Security.Cryptography;

namespace CSPS.Handler
{
    public class CollectionStoryReward : GenericHandler<CollectionStoryRewardRequest, CollectionStoryRewardResponse>
    {
        public override async Task<AbstractResponse<CollectionStoryRewardResponse>> HandleRequest(AbstractRequest<CollectionStoryRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionStoryRewardResponse();

            var pendingRewards = await UserManager.GetPendingCollectionRewards(request.Token.User_Id, provider);
            if (!pendingRewards.Any(x => x.CollectionID == request.Data.Params.CollectionStoryId))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Collection story with ID {request.Data.Params.CollectionStoryId} is not completed by current player."
                };
            }

            // grant reward
            var collectionDetails = CSVManager.CollectionRewards.FirstOrDefault(x => x.id == request.Data.Params.CollectionStoryId);
            if (collectionDetails == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Collection story with ID {request.Data.Params.CollectionStoryId} does not exist."
                };
            }

            var rewardDetail = CSVManager.Rewards.Where(x => x.id == collectionDetails.reward).ToList();
            var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
            if (nextReward.value != 0)
            {
                var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                if (rewardData != null)
                    result.RewardItem = new()
                    {
                        RewardId = 0,
                        ItemType = nextReward.type,
                        ItemId = 0,
                        ItemIndex = -1,
                        RewardItemObjList = rewardData
                    };
            }

            await UserManager.SetReceivedCollectionReward(request.Token.User_Id, request.Data.Params.CollectionStoryId, provider);
            result.CharCollectionStory = new()
            {
                ID = request.Data.Params.CollectionStoryId,
                State = 1
            };

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_GUARDIAN_STORY
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}