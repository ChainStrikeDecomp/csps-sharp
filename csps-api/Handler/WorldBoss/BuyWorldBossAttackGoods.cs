using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Diagnostics;

namespace CSPS.Handler
{
    public class BuyWorldBossAttackGoods : GenericHandler<BuyWorldBossAttackGoodsRequest, BuyWorldBossAttackGoodsResponse>
    {
        public override async Task<AbstractResponse<BuyWorldBossAttackGoodsResponse>> HandleRequest(AbstractRequest<BuyWorldBossAttackGoodsRequest> request, AbstractDataProvider provider)
        {
            var result = new BuyWorldBossAttackGoodsResponse();

            var season = await WorldBossManager.GetAttackSeason(request.Data.Params.Season, provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no active world boss attack season."
                };
            }

            var purchases = await WorldBossManager.GetGoodsPurchases(request.Token.User_Id, season.Id, WorldBossPurchaseType.ATTACK, provider);
            if (purchases == null)
            {
                purchases = new()
                {
                    PurchaseCount = 0
                };
            }

            // consume moonstones
            var totalCost = GameConstants.WORLD_BOSS_GOODS_PURCHASE_COST * (int)Math.Pow(2, purchases.PurchaseCount);
            var totalMoonstones = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
            if (totalMoonstones < totalCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Not enough moonstones for world boss refresh ({totalMoonstones} / {totalCost})."
                };
            }
            await ItemManager.SubtractTotalElyon(request.Token.User_Id, totalCost, provider);

            // grant goods and refresh limit
            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_DIMENSION_ENERGY_ATTACK, 2, provider);
            await DungeonManager.AddLimitPurchase(request.Token.User_Id, 150000, provider);
            await WorldBossManager.AddGoodsPurchase(request.Token.User_Id, season.Id, WorldBossPurchaseType.ATTACK, provider);

            var banList = await WorldBossManager.GetBanList(season.Id, provider);
            result.BanInfoList = banList.Select(x => new WorldBossBanInfoObj()
            {
                CharGroup = CSVManager.Characters[x.BanID].groupId,
                AttackRangeID = CSVManager.Characters[x.BanID].attackRange
            }).ToList();

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}