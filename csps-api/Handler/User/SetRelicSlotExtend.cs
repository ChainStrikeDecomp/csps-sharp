using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetRelicSlotExtend : GenericHandler<SetRelicSlotExtendRequest, SetRelicSlotExtendResponse>
    {
        public override async Task<AbstractResponse<SetRelicSlotExtendResponse>> HandleRequest(AbstractRequest<SetRelicSlotExtendRequest> request, AbstractDataProvider provider)
        {
            var result = new SetRelicSlotExtendResponse();

            var playerData = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);

            var extendData = CSVManager.GameData[(GameConstants.GAME_DATA_RELIC_SLOT_COST, request.Data.Params.GoodsType)];
            var totalCost = extendData.value02 * request.Data.Params.ExtendCount;
            var totalSlots = extendData.value01 * request.Data.Params.ExtendCount;

            if (totalSlots + playerData.RelicSlotCnt > CSVManager.GameData[(GameConstants.GAME_DATA_RELIC_SLOT_MAX, 0)].value01)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Extend would give more than the maximum slot count ({CSVManager.GameData[(GameConstants.GAME_DATA_RELIC_SLOT_MAX, 0)].value01})."
                };
            }

            switch (request.Data.Params.GoodsType)
            {
                case ItemConstants.GOODS_ELYON:
                    var totalMoonstones = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                    if (totalMoonstones < totalCost)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough moonstones for slot extend ({totalMoonstones} / {totalCost})."
                        };
                    }
                    await ItemManager.SubtractTotalElyon(request.Token.User_Id, totalCost, provider);
                    break;
                case ItemConstants.GOODS_GOLD:
                    var totalGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
                    if (totalGold < totalCost)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Not enough gold for slot extend ({totalGold} / {totalCost})."
                        };
                    }
                    await ItemManager.SubtractTotalGold(request.Token.User_Id, totalCost, provider);
                    break;
                default:
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Unknown goods type requested for slot extend."
                    };
            }

            await UserManager.AddSlots(request.Token.User_Id, "relic", totalSlots, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}