using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossAttackHp : GenericHandler<GetWorldBossAttackHpRequest, GetWorldBossAttackHpResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossAttackHpResponse>> HandleRequest(AbstractRequest<GetWorldBossAttackHpRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossAttackHpResponse();

            var season = await WorldBossManager.GetAttackSeason(request.Data.Params.Season, provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no active world boss attack season."
                };
            }

            result.MaxHp = season.BossHp;
            result.FromDamage = season.Damage;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}