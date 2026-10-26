using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetRefreshServerInfo : GenericHandler<SetRefreshServerInfoRequest, SetRefreshServerInfoResponse>
    {
        public override async Task<AbstractResponse<SetRefreshServerInfoResponse>> HandleRequest(AbstractRequest<SetRefreshServerInfoRequest> request, AbstractDataProvider provider)
        {
            var dungeonLimits = await DungeonManager.GetDungeonLimitsByUserID(request.Token.User_Id, provider);
            var worldBossData = await WorldBossManager.GetAttackInfo(provider);

            await UserManager.RefreshShopPurchaseLimits(request.Token.User_Id, provider);

            var response = new SetRefreshServerInfoResponse()
            {
                DungeonEnterLimitList = new(),
                ShopList = ShopObj.FromInfo(await UserManager.GetShopPurchases(request.Token.User_Id, provider)),
                WorldBossAttackInfo = worldBossData.EndTime == 0 ? null : new()
                {
                    Season = worldBossData.Id,
                    StartTime = worldBossData.StartTime,
                    EndTime = worldBossData.EndTime,
                    IconTime = worldBossData.IconTime,
                    BossId = worldBossData.BossId,
                    CurrentStep = worldBossData.CurrentStep,
                    NextStepTime = worldBossData.NextStepTime,
                    MaxHp = worldBossData.BossHp,
                    FromDamage = worldBossData.Damage,
                    LastUserId = worldBossData.LastUserId,
                    LastUserNickname = string.Empty,
                    BanInfo = new()
                }
            };

            foreach(var dungeon in dungeonLimits)
            {
                response.DungeonEnterLimitList.Add(DungeonEnterLimitLogObj.FromInfo(dungeon));
            }

            if (response.WorldBossAttackInfo != null)
            {
                var attackingUser = await UserManager.GetGameUserByUserID(worldBossData.LastUserId, provider);
                response.WorldBossAttackInfo.LastUserNickname = attackingUser.Nickname;
                foreach (var banInfo in await WorldBossManager.GetBanList(worldBossData.Id, provider))
                {
                    response.WorldBossAttackInfo.BanInfo.Add(banInfo.BanId);
                }
            }

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = response
            };
        }
    }
}