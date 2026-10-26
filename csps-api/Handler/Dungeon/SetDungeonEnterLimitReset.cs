using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetDungeonEnterLimitReset : GenericHandler<SetDungeonEnterLimitResetRequest, SetDungeonEnterLimitResetResponse>
    {
        public override async Task<AbstractResponse<SetDungeonEnterLimitResetResponse>> HandleRequest(AbstractRequest<SetDungeonEnterLimitResetRequest> request, AbstractDataProvider provider)
        {
            var result = new SetDungeonEnterLimitResetResponse();

            var stageDetails = CSVManager.DungeonStages[request.Data.Params.StageID];
            var chapterDetails = CSVManager.DungeonChapters[stageDetails.chapterId];

            var limitDetail = await DungeonManager.GetDungeonLimit(request.Token.User_Id, chapterDetails.limitId, provider);
            if (limitDetail == null)
            {
                limitDetail = new()
                {
                    PurchaseCount = 0
                };
            }

            var limit = CSVManager.DungeonLimits.FirstOrDefault(x => x.id == chapterDetails.limitId && x.purchaseCount == limitDetail.PurchaseCount + 1);
            if (limit == null || limitDetail.PurchaseCount >= limit.purchaseLimit)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Dungeon entry limits have already been refreshed the maximum times for today."
                };
            }

            switch (limit.price.materialType)
            {
                case ItemConstants.GOODS_ELYON:
                    var totalMoonstones = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                    if (totalMoonstones < limit.price.materialValue)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough moonstones for limit refresh ({totalMoonstones} / {limit.price.materialValue})."
                        };
                    }
                    await ItemManager.SubtractTotalElyon(request.Token.User_Id, limit.price.materialValue, provider);
                    break;
                case ItemConstants.GOODS_GOLD:
                    var totalGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
                    if (totalGold < limit.price.materialValue)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough gold for limit refresh ({totalGold} / {limit.price.materialValue})."
                        };
                    }
                    await ItemManager.SubtractTotalGold(request.Token.User_Id, limit.price.materialValue, provider);
                    break;
                default:
                    var totalItems = await ItemManager.GetGoodsCountByType(request.Token.User_Id, limit.price.materialType, provider);
                    if (totalItems < limit.price.materialValue)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough items for limit refresh ({totalItems} / {limit.price.materialValue})."
                        };
                    }
                    await ItemManager.UpdateGoods(request.Token.User_Id, limit.price.materialType, -limit.price.materialValue, provider);
                    break;
            }

            await DungeonManager.AddLimitPurchase(request.Token.User_Id, limit.id, provider);

            limitDetail.PurchaseCount += 1;
            limitDetail.EntryCount = 0;
            result.DungeonEnterLimitLogObj = DungeonEnterLimitLogObj.FromInfo(limitDetail);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}