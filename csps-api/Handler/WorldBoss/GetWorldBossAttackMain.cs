using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossAttackMain : GenericHandler<GetWorldBossAttackMainRequest, GetWorldBossAttackMainResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossAttackMainResponse>> HandleRequest(AbstractRequest<GetWorldBossAttackMainRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossAttackMainResponse();

            var attackSeason = await WorldBossManager.GetAttackSeason(provider);
            result.SeasonInfo = WorldBossAttackSeasonObj.FromInfo(attackSeason);

            var banList = await WorldBossManager.GetBanList(result.SeasonInfo.Season, provider);
            result.BanInfoList = banList.Select(x => new WorldBossBanInfoObj()
            {
                CharGroup = CSVManager.Characters[x.BanID].groupId,
                AttackRangeID = CSVManager.Characters[x.BanID].attackRange
            }).ToList();

            if (attackSeason != null)
            {
                if (attackSeason.CurrentStep == WorldBossAttackStep.DIE_BOSS)
                {
                    var attackingUser = await UserManager.GetGameUserByUserID(result.SeasonInfo.LastUserId, provider);
                    result.SeasonInfo.LastUserNickname = attackingUser.Nickname;
                }
                foreach (var banInfo in banList)
                {
                    result.SeasonInfo.BanInfo.Add(banInfo.BanID);
                }

                result.WorldBossAttackDamageRank = WorldBossAttackRankObj.FromInfo(await WorldBossManager.GetSeasonAttackRank(request.Token.User_Id, attackSeason.Id, provider));
                result.WorldBossAttackJoinRank = WorldBossAttackRankObj.FromInfo(await WorldBossManager.GetSeasonJoinRank(request.Token.User_Id, attackSeason.Id, provider));
            }

            var purchases = await WorldBossManager.GetGoodsPurchases(request.Token.User_Id, result.SeasonInfo.Season, WorldBossPurchaseType.ATTACK, provider);
            if (purchases == null)
            {
                purchases = new()
                {
                    PurchaseCount = 0
                };
            }
            result.GoodsBuyInfo = new()
            {
                Count = purchases.PurchaseCount,
                Price = GameConstants.WORLD_BOSS_GOODS_PURCHASE_COST * (int)Math.Pow(2, purchases.PurchaseCount)
            };

            result.FromDamage = attackSeason?.Damage ?? 0;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}