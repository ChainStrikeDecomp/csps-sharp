using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetDailyQuestReward : GenericHandler<GetDailyQuestRewardRequest, GetDailyQuestRewardResponse>
    {
        public override AbstractResponse<GetDailyQuestRewardResponse> HandleRequest(AbstractRequest<GetDailyQuestRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetDailyQuestRewardResponse();

            // check if the player has completed the quest.
            var questProgress = QuestManager.GetDailyQuestProgress(request.Token.User_Id, request.Data.Params.DailyQuestId, provider);
            if (questProgress == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Player has not made any progress for this quest."
                };
            }

            if (questProgress.IsCleared)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Player has already claimed quest rewards."
                };
            }

            var questDetail = QuestManager.GetDailyQuests(questID: questProgress.QuestID).FirstOrDefault();
            if (questDetail == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"No quest data exists with ID {questProgress.QuestID}."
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
            QuestManager.CompleteDailyQuest(request.Token.User_Id, request.Data.Params.DailyQuestId, provider);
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

            var dailyUpdate = QuestManager.AddDailyQuestProgressWithType(
                    request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_COLLECT_DAILY_CHALLENGE_REWARD
                );
            if (dailyUpdate != null) questUpdate.AddRange(dailyUpdate);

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
                DailyQuestUpdateList = questUpdate
            };
        }
    }
}