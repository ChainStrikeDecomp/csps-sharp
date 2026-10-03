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
        public override AbstractResponse<GetQuestAchievementRewardResponse> HandleRequest(AbstractRequest<GetQuestAchievementRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetQuestAchievementRewardResponse();

            // check if the player has completed the quest.
            var questProgress = QuestManager.GetQuestProgress(request.Token.User_Id, request.Data.Params.QuestAchievementId, provider);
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
            QuestManager.CompleteQuest(request.Token.User_Id, request.Data.Params.QuestAchievementId, provider);
            var questUpdate = new List<QuestProgressObj>()
            {
                new()
                {
                    ID = questDetail.id,
                    RewardId = questDetail.rewardId,
                    Type = questDetail.type,
                    ConditionValue = questDetail.conditionValue,
                    InsertTime = questProgress.InsertTime
                }
            };

            if (questDetail.type == QuestConstants.QUEST_TYPE_TRAINING_MISSION)
            {
                var trainingUpdate = QuestManager.AddQuestProgressWithType(
                    request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_TRAINING_MISSION_COMPLETE, conditionType: questDetail.group
                );
                if (trainingUpdate != null) questUpdate.AddRange(trainingUpdate);
            }

            var rewardDetail = CSVManager.Rewards.Where(x => x.id == questDetail.rewardId).ToList();
            var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
            var rewardData = UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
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

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result,
                QuestAchievementUpdateList = questUpdate
            };
        }
    }
}