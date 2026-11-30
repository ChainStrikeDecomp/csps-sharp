using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class TurnWorldBossAttack : GenericHandler<TurnWorldBossAttackRequest, TurnWorldBossAttackResponse>
    {
        public override async Task<AbstractResponse<TurnWorldBossAttackResponse>> HandleRequest(AbstractRequest<TurnWorldBossAttackRequest> request, AbstractDataProvider provider)
        {
            var result = new TurnWorldBossAttackResponse();

            var season = await WorldBossManager.GetAttackSeason(request.Data.Params.Season, provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no active world boss attack season."
                };
            }

            // apply damage
            await WorldBossManager.AddPlayerTurnDamage(request.Token.User_Id, season.Id, request.Data.Params.TurnDamage, provider);

            season = await WorldBossManager.GetAttackSeason(request.Data.Params.Season, provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no active world boss attack season."
                };
            }

            result.MaxHP = season.BossHp;
            result.FromDamage = season.Damage;

            if (season.CurrentStep == WorldBossAttackStep.DIE_BOSS)
            {
                var attackingUser = await UserManager.GetGameUserByUserID(season.LastUserId, provider);
                result.LastNickname = attackingUser.Nickname;
            }
            else
            {
                result.LastNickname = string.Empty;
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}