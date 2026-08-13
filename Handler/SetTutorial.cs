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

            RewardItem reward = null;
            if (allRewards.Count > 0)
            {
                var rewardsForId = allRewards.Where(x => x.id == allRewards[0].id).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardsForId, x => x.weight);

                reward = new()
                {
                    RewardId = nextReward.id,
                    ItemType = nextReward.type,
                    ItemId = nextReward.output,
                    ItemIndex = rewardsForId.IndexOf(nextReward),
                    RewardItemObjList = new()
                    {
                        new()
                        {
                            ItemId = nextReward.output,
                            Count = nextReward.value
                        }
                    }
                };
            }

            return new()
            {
                Result = new()
                {
                    RewardItem = reward,
                    StoryRemainReward = Math.Max(0, allRewards.Count - 1)
                },
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK
            };
        }
    }
}