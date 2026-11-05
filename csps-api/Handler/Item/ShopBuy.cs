using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class ShopBuy : GenericHandler<ShopBuyRequest, ShopBuyResponse>
    {
        public override async Task<AbstractResponse<ShopBuyResponse>> HandleRequest(AbstractRequest<ShopBuyRequest> request, AbstractDataProvider provider)
        {
            var result = new ShopBuyResponse();

            await UserManager.RefreshShopPurchaseLimits(request.Token.User_Id, provider);

            // look up the shop
            var shopDetail = CSVManager.ShopDetails[request.Data.Params.ShopID];

            // check player purchase limits
            var purchaseLimits = await UserManager.GetShopPurchaseInfo(request.Token.User_Id, request.Data.Params.ShopID, provider);
            if (purchaseLimits == null)
            {
                purchaseLimits = new() { PurchaseCount = 0 };
            }

            if (shopDetail.purchaseLimit != PurchaseLimitType.NONE && purchaseLimits.PurchaseCount >= shopDetail.purchaseCount)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Requested package has already been purchased the maximum number of times."
                };
            }

            // update purchase limit
            await UserManager.AddShopPurchaseLimitCount(request.Token.User_Id, shopDetail, provider);

            // claim cost
            if (shopDetail.priceType == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Real money shop is not supported; if you see this something went wrong; contact the developer."
                };
            }

            var goodsCost = (int)shopDetail.priceValue;
            switch (shopDetail.priceType)
            {
                case ItemConstants.GOODS_ELYON:
                    var totalMoonstones = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                    if (totalMoonstones < goodsCost)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough moonstones for shop purchase ({totalMoonstones} / {goodsCost})."
                        };
                    }
                    await ItemManager.SubtractTotalElyon(request.Token.User_Id, goodsCost, provider);
                    break;
                case ItemConstants.GOODS_GOLD:
                    var totalGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
                    if (totalGold < goodsCost)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough gold for shop purchase ({totalGold} / {goodsCost})."
                        };
                    }
                    await ItemManager.SubtractTotalGold(request.Token.User_Id, goodsCost, provider);
                    break;
                default:
                    var totalItems = await ItemManager.GetGoodsCountByType(request.Token.User_Id, shopDetail.priceType, provider);
                    if (totalItems < goodsCost)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough items for shop purchase ({totalItems} / {goodsCost})."
                        };
                    }
                    await ItemManager.UpdateGoods(request.Token.User_Id, shopDetail.priceType, -goodsCost, provider);
                    break;
            }

            if (!shopDetail.sendMail)
                result.RewardItemList = new();

            var packageData = CSVManager.Packages.Where(x => x.id == shopDetail.package);
            foreach (var reward in packageData)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == reward.rewardId).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    if (shopDetail.sendMail)
                    {
                        await UserManager.AddRewardToMailbox(
                            request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_SHOP, provider, 
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), shop: shopDetail.id, description: "letter_package_001"
                        );
                    }
                    else
                    {
                        var (insertedReward, rewardID, rewardType) = await UserManager.GrantRewardPackageAware(request.Token.User_Id, nextReward, provider);
                        if (insertedReward != null)
                        {
                            result.RewardItemList.Add(new()
                            {
                                RewardId = nextReward.id,
                                ItemType = rewardType,
                                ItemId = rewardID,
                                ItemIndex = -1,
                                RewardItemObjList = insertedReward
                            });
                        } 
                    }
                }
            }

            result.ShopList = ShopObj.FromInfo(await UserManager.GetShopPurchases(request.Token.User_Id, provider));

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_PURCHASE_SHOP, conditionType: shopDetail.type
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}