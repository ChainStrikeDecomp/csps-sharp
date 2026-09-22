using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetTutorial : GenericHandler<SetTutorialRequest, SetTutorialResponse>
    {
        public override AbstractResponse<SetTutorialResponse> HandleRequest(AbstractRequest<SetTutorialRequest> request, AbstractDataProvider provider)
        {
            var orderID = request.Data.Params.Order;
            var completedTutorials = QuestManager.GetCompletedTutorialsByUserID(request.Token.User_Id, provider);
            var newTutorials = request.Data.Params.TutorialIdList.Where(x => !completedTutorials.Any(y => y.TutorialID == x && (y.OrderID == orderID || orderID == 0)));

            var allRewards = new List<RewardData>();

            foreach (var tutorial in newTutorials)
            {
                if (orderID == 0)
                {
                    var allTutorials = CSVManager.Tutorials.Where(x => x.id == tutorial);
                    foreach(var subtutorial in allTutorials)
                    {
                        QuestManager.CompleteTutorial(request.Token.User_Id, tutorial, subtutorial.order, provider);
                        allRewards.AddRange(CSVManager.Rewards.Where(x => x.id == subtutorial.rewardID));
                    }
                }
                else
                {
                    QuestManager.CompleteTutorial(request.Token.User_Id, tutorial, orderID, provider);
                    var subtutorial = CSVManager.Tutorials.First(x => x.id == tutorial && x.order == orderID);
                    allRewards.AddRange(CSVManager.Rewards.Where(x => x.id == subtutorial.rewardID));
                }
            }

            List<RewardItem.Object> rewardList = new();
            RewardItem reward = null;
            if (allRewards.Count > 0)
            {
                reward = new()
                {
                    RewardId = allRewards[0].id,
                    ItemType = allRewards[0].type,
                    ItemId = allRewards[0].output,
                    ItemIndex = 0,
                    RewardItemObjList = new()
                };

                foreach (var rewardId in allRewards.Select(x => x.id).Distinct())
                {
                    var rewardsForId = allRewards.Where(x => x.id == rewardId).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardsForId, x => x.weight);
                    var rewardData = UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                    if (rewardData == null)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = "Not enough character or equipment slots to receive tutorial rewards."
                        };
                    }
                    reward.RewardItemObjList.AddRange(rewardData);
                }
            }

            return new()
            {
                Result = new()
                {
                    RewardItem = reward,
                    StoryRemainReward = UserManager.GetPendingCollectionRewardCount(request.Token.User_Id, provider)
                },
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK
            };
        }
    }
}