using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using GenHTTP.Engine.Shared.Types;

namespace CSPS.Handler
{
    public class GetWorldBossAttackMain : GenericHandler<GetWorldBossAttackMainRequest, GetWorldBossAttackMainResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossAttackMainResponse>> HandleRequest(AbstractRequest<GetWorldBossAttackMainRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossAttackMainResponse();

            // THIS IS ESSENTIALLY UNIMPLEMENTED, FIX LATER
            result.SeasonInfo = WorldBossAttackSeasonObj.FromInfo(await WorldBossManager.GetAttackSeason(provider));
            if (result.SeasonInfo != null)
            {
                if (result.SeasonInfo.CurrentStep == GameConstants.WORLD_BOSS_AMBUSH_DIE_STEP)
                {
                    var attackingUser = await UserManager.GetGameUserByUserID(result.SeasonInfo.LastUserId, provider);
                    result.SeasonInfo.LastUserNickname = attackingUser.Nickname;
                }
                foreach (var banInfo in await WorldBossManager.GetBanList(result.SeasonInfo.Season, provider))
                {
                    result.SeasonInfo.BanInfo.Add(banInfo.BanId);
                }
            }

            result.WorldBossAttackDamageRank = new()
            {
                UserID = request.Token.User_Id,
                Index = 0,
                Score = 0
            };

            result.WorldBossAttackJoinRank = new()
            {
                UserID = request.Token.User_Id,
                Index = 0,
                Score = 0
            };

            result.BanInfoList = new();
            result.GoodsBuyInfo = new()
            {
                Count = 0,
                Price = 1
            };
            result.FromDamage = 0;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}