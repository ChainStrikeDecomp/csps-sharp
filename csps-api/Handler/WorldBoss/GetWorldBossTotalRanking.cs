using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossTotalRanking : GenericHandler<GetWorldBossTotalRankingRequest, GetWorldBossTotalRankingResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossTotalRankingResponse>> HandleRequest(AbstractRequest<GetWorldBossTotalRankingRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossTotalRankingResponse();

            var season = await WorldBossManager.GetMainSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no active world boss season."
                };
            }

            var seasonRanking = await WorldBossManager.GetSeasonRecord(request.Token.User_Id, season.ID, provider);
            result.MyInfo = new()
            {
                BestSeasonDamage = seasonRanking?.TotalDamage ?? 0,
                Rank = seasonRanking?.Rank ?? 9999
            };

            var userSeasonRanking = await WorldBossManager.GetSeasonRankLeaderboard(season.ID, provider);
            result.RankList = userSeasonRanking;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}