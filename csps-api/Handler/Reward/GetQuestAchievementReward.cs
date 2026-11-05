using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetQuestAchievementReward : GenericHandler<GetQuestAchievementRewardRequest, GetQuestAchievementRewardResponse>
    {
        public override async Task<AbstractResponse<GetQuestAchievementRewardResponse>> HandleRequest(AbstractRequest<GetQuestAchievementRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetQuestAchievementRewardResponse();

            // check if the player has completed the quest.
            var questProgress = await QuestManager.GetQuestProgress(request.Token.User_Id, request.Data.Params.QuestAchievementId, provider);
            if (questProgress == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Player has not made any progress for this quest."
                };
            }

            if (questProgress.ReceivedReward)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Player has already claimed quest rewards."
                };
            }

            var questDetail = QuestManager.GetQuests(questID: questProgress.ID).FirstOrDefault();
            if (questDetail == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"No quest data exists with ID {questProgress.ID}."
                };
            }

            if (questProgress.Progress < questDetail.conditionValue)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Quest is not completed yet ({questProgress.Progress} / {questDetail.conditionValue})."
                };
            }

            // complete quest
            await QuestManager.CompleteQuest(request.Token.User_Id, request.Data.Params.QuestAchievementId, provider);

            if (questDetail.type == QuestConstants.QUEST_TYPE_TRAINING_MISSION)
            {
                await QuestManager.AddQuestProgressWithType(
                    request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_TRAINING_MISSION_COMPLETE, conditionType: questDetail.group
                );
            }

            var rewardDetail = CSVManager.Rewards.Where(x => x.id == questDetail.rewardId).ToList();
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
            result.RewardObj = new()
            {
                RewardId = nextReward.id,
                ItemType = nextReward.type,
                ItemId = nextReward.output,
                ItemIndex = 0,
                RewardItemObjList = rewardData
            };

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_GROUP, conditionType: request.Data.Params.QuestAchievementId
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}