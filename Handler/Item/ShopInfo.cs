using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class ShopInfo : GenericHandler<ShopInfoRequest, ShopInfoResponse>
    {
        public override AbstractResponse<ShopInfoResponse> HandleRequest(AbstractRequest<ShopInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new ShopInfoResponse();

            UserManager.RefreshShopPurchaseLimits(request.Token.User_Id, provider);

            var magicShopData = UserManager.GetMagicShopData(request.Token.User_Id, provider);

            result.ShopList = ShopObj.FromInfo(UserManager.GetShopPurchases(request.Token.User_Id, provider));
            result.MagicShop = new() { NextUpdateTime = magicShopData.UpdateTime, OpenSlotCount = magicShopData.SlotCount };

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}