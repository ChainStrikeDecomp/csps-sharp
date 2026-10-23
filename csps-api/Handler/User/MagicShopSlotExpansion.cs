using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class MagicShopSlotExpansion : GenericHandler<MagicShopSlotExpansionRequest, MagicShopSlotExpansionResponse>
    {
        public override AbstractResponse<MagicShopSlotExpansionResponse> HandleRequest(AbstractRequest<MagicShopSlotExpansionRequest> request, AbstractDataProvider provider)
        {
            var result = new MagicShopSlotExpansionResponse();

            var maxSlots = CSVManager.GameData[(GameConstants.GAME_DATA_MAGIC_SHOP_MAX_SLOTS, 0)].value01;
            var magicShopData = UserManager.GetMagicShopData(request.Token.User_Id, provider);

            if (magicShopData.SlotCount >= maxSlots)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Already at maximum shop slots."
                };
            }

            var slotCost = CSVManager.MagicShopUnlocks[magicShopData.SlotCount + 1];
            switch (slotCost.goodsType)
            {
                case ItemConstants.GOODS_ELYON:
                    var totalMoonstones = ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                    if (totalMoonstones < slotCost.cost)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough moonstones for shop slot unlock ({totalMoonstones} / {slotCost.cost})."
                        };
                    }
                    ItemManager.SubtractTotalElyon(request.Token.User_Id, slotCost.cost, provider);
                    break;
                case ItemConstants.GOODS_GOLD:
                    var totalGold = ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
                    if (totalGold < slotCost.cost)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough gold for shop slot unlock ({totalGold} / {slotCost.cost})."
                        };
                    }
                    ItemManager.SubtractTotalGold(request.Token.User_Id, slotCost.cost, provider);
                    break;
                default:
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Unknown cost for slots."
                    };
            }

            UserManager.AddMagicShopSlot(request.Token.User_Id, provider);

            magicShopData = UserManager.GetMagicShopData(request.Token.User_Id, provider);
            result.MagicShop = new() { NextUpdateTime = magicShopData.UpdateTime, OpenSlotCount = magicShopData.SlotCount };

            var magicShopSlots = UserManager.GetMagicShopSlots(request.Token.User_Id, provider);
            var magicShopEquipment = UserManager.GetMagicShopEquipment(request.Token.User_Id, provider);

            result.MagicShopSlot = MagicShopSlotObj.FromInfo(magicShopSlots.First(x => x.SlotNumber == magicShopData.SlotCount - 1), magicShopEquipment);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}