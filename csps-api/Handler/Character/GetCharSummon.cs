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
        public override async Task<AbstractResponse<GetCharSummonResponse>> HandleRequest(AbstractRequest<GetCharSummonRequest> request, AbstractDataProvider provider)
        {
            var result = new GetCharSummonResponse();

            // check the summon data
            var summonData = CSVManager.SummonData.Where(x => x.id == request.Data.Params.SummonId).ToList();
            if (summonData.Count == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "Requested summon without providing materials."
                };
            }

            // select a result from the summon data
            var selectedSummonData = CSPSUtil.GetRandomItem(summonData, x => x.weight);

            result.FreeSummonCheck = 0;
            // check if this summon type qualifies for a free summon
            if (ItemConstants.FREE_SUMMON_IDS.Contains(request.Data.Params.SummonId))
            {
                var freeSummonDetail = await ItemManager.GetFreeSummonDetails(request.Token.User_Id, request.Data.Params.SummonId, provider);
                if (freeSummonDetail.NextFreeSummonTime < CSPSUtil.GetShortTimestamp())
                {
                    var timestamp = await ItemManager.UpdateFreeSummonTime(request.Token.User_Id, request.Data.Params.SummonId, provider);
                    result.FreeSummonCheck = 1;
                    result.FreeSummonTime = timestamp;
                }
            }

            // check the result to see if enough tickets and gold are owned
            if (result.FreeSummonCheck == 0)
            {
                var gold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
                if (gold < selectedSummonData.goldPrice)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_RESTART,
                        ErrorMessage = $"Not enough gold ({gold} / {selectedSummonData.goldPrice})."
                    };
                }

                var totalTicket = await ItemManager.GetGoodsCountByType(request.Token.User_Id, selectedSummonData.tokenType, provider);
                if (selectedSummonData.tokenType == ItemConstants.GOODS_ELYON) totalTicket = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                if (totalTicket < selectedSummonData.tokenPrice)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_RESTART,
                        ErrorMessage = $"Not enough summoning materials ({totalTicket} / {selectedSummonData.tokenPrice})."
                    };
                }

                // claim goods from the user
                if (selectedSummonData.tokenType == ItemConstants.GOODS_ELYON)
                {
                    await ItemManager.SubtractTotalElyon(request.Token.User_Id, selectedSummonData.tokenPrice, provider);
                }
                else
                {
                    await ItemManager.UpdateGoods(request.Token.User_Id, selectedSummonData.tokenType, -selectedSummonData.tokenPrice, provider);
                }
                await ItemManager.SubtractTotalGold(request.Token.User_Id, selectedSummonData.goldPrice, provider);
            }

            // grant summon points
            await UserManager.AddSummonPoints(request.Token.User_Id, selectedSummonData.gainPoints, provider);

            result.RewardList = new();
            var totalCount = selectedSummonData.repeatCount;
            while (totalCount-- > 0)
            {
                selectedSummonData = CSPSUtil.GetRandomItem(summonData, x => x.weight);
                var possibleRewards = CSVManager.Rewards.Where(x => x.id == selectedSummonData.rewardList);
                var selectedReward = CSPSUtil.GetRandomItem(possibleRewards, x => x.weight);

                if (request.Data.Params.RewardId != 0 && ItemConstants.SELECT_SUMMON_IDS.Contains(selectedSummonData.tokenType))
                {
                    selectedReward = possibleRewards.First(x => x.output == request.Data.Params.RewardId);
                }

                var rewardData = await UserManager.GrantReward(request.Token.User_Id, selectedReward, provider);
                if (rewardData == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Not enough character slots to complete summon."
                    };
                }
                result.RewardList.Add(new()
                {
                    RewardId = selectedSummonData.rewardList,
                    ItemType = ItemConstants.GOODS_CHAR,
                    ItemId = selectedReward.output,
                    ItemIndex = 0,
                    RewardItemObjList = rewardData
                });
                var characterDetail = CSVManager.Characters[selectedReward.output];
                if (characterDetail.naturalGrade == 5)
                {
                    await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                        conditionMode: QuestConstants.QUEST_CONDITION_SUMMON_5_STAR_GUARDIAN
                    );
                }
            }

            var summonPoints = await UserManager.GetSummonPointsByUserID(request.Token.User_Id, provider);
            result.SummonPoint = summonPoints.SummonPoint;

            result.StoryRemainReward = await UserManager.GetPendingCollectionRewardCount(request.Token.User_Id, provider);

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_SUMMON_GUARDIAN, conditionType: request.Data.Params.SummonId, includeEmptyType: true
            );

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = result
            };
        }
    }
}