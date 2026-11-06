using CSPS.Chat;
using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetEquipmentMaking : GenericHandler<GetEquipmentMakingRequest, GetEquipmentMakingResponse>
    {
        public override async Task<AbstractResponse<GetEquipmentMakingResponse>> HandleRequest(AbstractRequest<GetEquipmentMakingRequest> request, AbstractDataProvider provider)
        {
            var result = new GetEquipmentMakingResponse();

            var craftData = CSVManager.ItemCrafts[request.Data.Params.MakingRelicId];
            if (craftData.craftType == ItemCraftType.DIRECTION)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Tried to use equipment crafting endpoint for item crafts."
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
                var materialCost = craftData.baseMaterial.materialValue;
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
                var materialCost = craftData.additionalMaterial.materialValue;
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
            var goldCost = craftData.goldCost;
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
                var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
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

            if (craftData.craftType == ItemCraftType.EQUIPMENT)
            {
                await QuestManager.AddQuestProgressWithType(
                    request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_CRAFT_EQUIPMENT, conditionType: request.Data.Params.MakingRelicId, includeEmptyType: true
                );

                var resultEquipment = result.RewardItemObj.RewardItemObjList[0] as EquipmentInfo;
                if (resultEquipment != null && resultEquipment.SubOptTypeList.Count == 4 && resultEquipment.Grade == 6)
                {
                    await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.EquipMaking, resultEquipment);
                }
            }
            else if (craftData.craftType == ItemCraftType.RELIC)
            {
                await QuestManager.AddQuestProgressWithType(
                    request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_CRAFT_RELIC, conditionType: request.Data.Params.MakingRelicId, includeEmptyType: true
                );

                var resultEquipment = result.RewardItemObj.RewardItemObjList[0] as EquipmentInfo;
                if (resultEquipment != null && resultEquipment.SubOptTypeList.Count == 4)
                {
                    await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.RelicMaking, resultEquipment);
                }
            }

            await QuestManager.AddQuestProgressWithType(
                request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_CRAFT_EQUIP_OR_RELIC, includeEmptyType: true
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}