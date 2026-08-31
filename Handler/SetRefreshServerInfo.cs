using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetRefreshServerInfo : GenericHandler<SetRefreshServerInfoRequest, SetRefreshServerInfoResponse>
    {
        public override AbstractResponse<SetRefreshServerInfoResponse> HandleRequest(AbstractRequest<SetRefreshServerInfoRequest> request, AbstractDataProvider provider)
        {
            var dungeonLimits = DungeonManager.GetDungeonLimitsByUserID(request.Token.User_Id, provider);
            var worldBossData = WorldBossManager.GetAttackInfo(provider);

            var response = new SetRefreshServerInfoResponse()
            {
                DungeonEnterLimitList = new(),
                ShopList = new(), // TODO: implementation?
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
                response.DungeonEnterLimitList.Add(new()
                {
                    LimitId = dungeon.LimitID,
                    LimitCount = dungeon.LimitCount,
                    PurchaseCount = dungeon.PurchaseCount,
                    ResetTime = dungeon.ResetTime
                });
            }

            if (response.WorldBossAttackInfo != null)
            {
                var attackingUser = UserManager.GetGameUserByUserID(worldBossData.LastUserId, provider);
                response.WorldBossAttackInfo.LastUserNickname = attackingUser.Nickname;
                foreach (var banInfo in WorldBossManager.GetBanList(worldBossData.Id, provider))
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