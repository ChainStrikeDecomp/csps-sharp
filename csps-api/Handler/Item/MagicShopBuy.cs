using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class MagicShopBuy : GenericHandler<MagicShopBuyRequest, MagicShopBuyResponse>
    {
        public override async Task<AbstractResponse<MagicShopBuyResponse>> HandleRequest(AbstractRequest<MagicShopBuyRequest> request, AbstractDataProvider provider)
        {
            var result = new MagicShopBuyResponse();

            var slot = await UserManager.GetMagicShopSlot(request.Token.User_Id, request.Data.Params.SlotNum - 1, provider);
            if (slot == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Couldn't find magic shop slot with index {request.Data.Params.SlotNum}."
                };
            }

            if (slot.Purchased)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Magic shop slot {request.Data.Params.SlotNum} was already purchased."
                };
            }

            var equipmentDetail = await UserManager.GetMagicShopEquipment(request.Token.User_Id, provider);
            var slotObj = MagicShopSlotObj.FromInfo(slot, equipmentDetail);

            switch (slotObj.GoodsType)
            {
                case ItemConstants.GOODS_ELYON:
                    var totalMoonstones = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                    if (totalMoonstones < slotObj.GoodsPrice)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough moonstones for shop slot purchase ({totalMoonstones} / {slotObj.GoodsPrice})."
                        };
                    }
                    await ItemManager.SubtractTotalElyon(request.Token.User_Id, slotObj.GoodsPrice, provider);
                    break;
                case ItemConstants.GOODS_GOLD:
                    var totalGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
                    if (totalGold < slotObj.GoodsPrice)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough gold for shop slot purchase ({totalGold} / {slotObj.GoodsPrice})."
                        };
                    }
                    await ItemManager.SubtractTotalGold(request.Token.User_Id, slotObj.GoodsPrice, provider);
                    break;
                default:
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Unknown cost for shop."
                    };
            }

            if (slot.RewardType == ItemConstants.GOODS_EQUIPMENT)
            {
                if (slotObj.Equipment == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Equipment data was invalid during purchase."
                    };
                }
                var reward = await UserManager.GrantShopEquipment(request.Token.User_Id, slotObj.Equipment, provider);
                if (reward != null)
                {
                    result.RewardItem = new()
                    {
                        RewardId = 0,
                        ItemType = ItemConstants.GOODS_EQUIPMENT,
                        ItemId = 0,
                        ItemIndex = -1,
                        RewardItemObjList = reward
                    };
                }
            }
            else
            {
                var reward = await UserManager.GrantReward(request.Token.User_Id, new() { type = slot.RewardType, output = slot.RewardID, value = slot.RewardValue }, provider);
                if (reward != null)
                {
                    result.RewardItem = new()
                    {
                        RewardId = 0,
                        ItemType = slot.RewardType,
                        ItemId = 0,
                        ItemIndex = -1,
                        RewardItemObjList = reward
                    };
                }
            }

            await UserManager.SetMagicShopSlotPurchased(request.Token.User_Id, request.Data.Params.SlotNum - 1, provider);
            result.MagicShopSlot = MagicShopSlotObj.FromInfo(await UserManager.GetMagicShopSlot(request.Token.User_Id, request.Data.Params.SlotNum - 1, provider), new());

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_PURCHASE_MAGIC_SHOP
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}