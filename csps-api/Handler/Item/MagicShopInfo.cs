using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class MagicShopInfo : GenericHandler<MagicShopInfoRequest, MagicShopInfoResponse>
    {
        public override async Task<AbstractResponse<MagicShopInfoResponse>> HandleRequest(AbstractRequest<MagicShopInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new MagicShopInfoResponse();

            // the user may be requesting an early refresh.
            if (request.Data.Params.PaymentRenewal)
            {
                var refreshData = CSVManager.GameData[(GameConstants.GAME_DATA_MAGIC_SHOP_REFRESH_COST, 0)];
                switch (refreshData.value01)
                {
                    case ItemConstants.GOODS_ELYON:
                        var totalMoonstones = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                        if (totalMoonstones < refreshData.value02)
                        {
                            return new()
                            {
                                ErrorCode = ResultConstants.RESULT_ERROR,
                                ErrorMessage = $"Not enough moonstones for shop refresh ({totalMoonstones} / {refreshData.value02})."
                            };
                        }
                        await ItemManager.SubtractTotalElyon(request.Token.User_Id, refreshData.value02, provider);
                        break;
                    case ItemConstants.GOODS_GOLD:
                        var totalGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
                        if (totalGold < refreshData.value02)
                        {
                            return new()
                            {
                                ErrorCode = ResultConstants.RESULT_ERROR,
                                ErrorMessage = $"Not enough gold for shop refresh ({totalGold} / {refreshData.value02})."
                            };
                        }
                        await ItemManager.SubtractTotalGold(request.Token.User_Id, refreshData.value02, provider);
                        break;
                    default:
                        var totalItems = await ItemManager.GetGoodsCountByType(request.Token.User_Id, refreshData.value01, provider);
                        if (totalItems < refreshData.value02)
                        {
                            return new()
                            {
                                ErrorCode = ResultConstants.RESULT_ERROR,
                                ErrorMessage = $"Not enough items for shop refresh ({totalItems} / {refreshData.value02})."
                            };
                        }
                        await ItemManager.UpdateGoods(request.Token.User_Id, refreshData.value01, -refreshData.value02, provider);
                        break;
                }
                await UserManager.UpdateMagicShopData(request.Token.User_Id, provider);
            }

            // this will trigger on-time refresh if needed.
            var magicShopData = await UserManager.GetMagicShopData(request.Token.User_Id, provider);

            result.MagicShop = new() { NextUpdateTime = magicShopData.UpdateTime, OpenSlotCount = magicShopData.SlotCount };

            var magicShopSlots = await UserManager.GetMagicShopSlots(request.Token.User_Id, provider);
            var magicShopEquipment = await UserManager.GetMagicShopEquipment(request.Token.User_Id, provider);

            result.MagicShopSlotList = MagicShopSlotObj.FromInfo(magicShopSlots, magicShopEquipment);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}