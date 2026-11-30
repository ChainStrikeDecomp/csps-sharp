using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossAttackRanking : GenericHandler<GetWorldBossAttackRankingRequest, GetWorldBossAttackRankingResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossAttackRankingResponse>> HandleRequest(AbstractRequest<GetWorldBossAttackRankingRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossAttackRankingResponse();

            var season = await WorldBossManager.GetAttackSeason(request.Data.Params.Season, provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no active world boss attack season."
                };
            }

            if (request.Data.Params.RankingType == GameConstants.WORLD_BOSS_DAMAGE_RANKING)
            {
                result.UserRank = WorldBossAttackRankObj.FromInfo(await WorldBossManager.GetSeasonAttackRank(request.Token.User_Id, season.Id, provider));
                result.RankList = WorldBossAttackPlayerRankObj.FromInfo(await WorldBossManager.GetSeasonAttackRankLeaderboard(season.Id, provider));
            }
            else if (request.Data.Params.RankingType == GameConstants.WORLD_BOSS_JOIN_RANKING)
            {
                result.UserRank = WorldBossAttackRankObj.FromInfo(await WorldBossManager.GetSeasonJoinRank(request.Token.User_Id, season.Id, provider));
                result.RankList = WorldBossAttackPlayerRankObj.FromInfo(await WorldBossManager.GetSeasonJoinRankLeaderboard(season.Id, provider));
            }
            else
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Invalid ranking type to check."
                };
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}