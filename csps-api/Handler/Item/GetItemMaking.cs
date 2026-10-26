using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetItemMaking : GenericHandler<GetItemMakingRequest, GetItemMakingResponse>
    {
        public override async Task<AbstractResponse<GetItemMakingResponse>> HandleRequest(AbstractRequest<GetItemMakingRequest> request, AbstractDataProvider provider)
        {
            var result = new GetItemMakingResponse();

            var count = request.Data.Params.Count;
            if (count == 0) count = 1;

            var craftData = CSVManager.ItemCrafts[request.Data.Params.MakingItemId];
            if (craftData.craftType != ItemCraftType.DIRECTION)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Tried to use item crafting endpoint for equipment crafts."
                };
            }

            // claim input items
            var items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);

            if (craftData.baseMaterial.materialId != 0)
            {
                if (craftData.baseMaterial.materialType != ItemConstants.GOODS_ITEM)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Invalid material type for item crafting."
                    };
                }

                var ownedCount = items.Find(x => x.ItemId == craftData.baseMaterial.materialId);
                var materialCost = craftData.baseMaterial.materialValue * count;
                if (ownedCount == null || ownedCount.Count < materialCost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to craft this item ({(ownedCount != null ? ownedCount.Count : 0)} / {materialCost})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, craftData.baseMaterial.materialId, -materialCost, provider);
            }

            if (craftData.additionalMaterial.materialId != 0)
            {
                if (craftData.additionalMaterial.materialType != ItemConstants.GOODS_ITEM)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Invalid material type for item crafting."
                    };
                }

                var ownedCount = items.Find(x => x.ItemId == craftData.additionalMaterial.materialId);
                var materialCost = craftData.additionalMaterial.materialValue * count;
                if (ownedCount == null || ownedCount.Count < materialCost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to craft this item ({(ownedCount != null ? ownedCount.Count : 0)} / {materialCost})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, craftData.additionalMaterial.materialId, -materialCost, provider);
            }

            var goldCount = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            var goldCost = craftData.goldCost * count;
            if (goldCount < goldCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to craft this item ({goldCount} / {goldCost})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, goldCost, provider);

            // grant
            var rewardDetail = CSVManager.Rewards.Where(x => x.id == craftData.rewardId).ToList();
            var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
            if (nextReward.value != 0)
            {
                var tempReward = new RewardData() { id = nextReward.id, value = nextReward.value * count, output = nextReward.output, type = nextReward.type, weight = nextReward.weight };
                var rewardData = await UserManager.GrantReward(request.Token.User_Id, tempReward, provider);
                if (rewardData != null)
                    result.RewardItemObj = new()
                    {
                        RewardId = 0,
                        ItemType = nextReward.type,
                        ItemId = 0,
                        ItemIndex = -1,
                        RewardItemObjList = rewardData
                    };
            }

            // refresh items
            items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
            result.UseItemList = new();
            if (craftData.baseMaterial.materialId != 0)
            {
                result.UseItemList.Add(new()
                {
                    ItemId = craftData.baseMaterial.materialId,
                    Count = items.First(x => x.ItemId == craftData.baseMaterial.materialId).Count
                });
            }
            if (craftData.additionalMaterial.materialId != 0)
            {
                result.UseItemList.Add(new()
                {
                    ItemId = craftData.additionalMaterial.materialId,
                    Count = items.First(x => x.ItemId == craftData.additionalMaterial.materialId).Count
                });
            }

            await QuestManager.AddQuestProgressWithType(
                request.Token.User_Id, request.Data.Params.Count, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CRAFT_DIRECTION_STONE, conditionType: request.Data.Params.MakingItemId, includeEmptyType: true
            );
            await QuestManager.AddQuestProgressWithType(
                request.Token.User_Id, request.Data.Params.Count, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CRAFT_STONE
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}