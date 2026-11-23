using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossUserRecord : GenericHandler<GetWorldBossUserRecordRequest, GetWorldBossUserRecordResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossUserRecordResponse>> HandleRequest(AbstractRequest<GetWorldBossUserRecordRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossUserRecordResponse();

            var season = await WorldBossManager.GetMainSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no active world boss season."
                };
            }

            result.CurrentSeason = new();
            result.BestSeason = new();

            var seasonRanking = await WorldBossManager.GetSeasonBossRank(request.Token.User_Id, season.ID, request.Data.Params.BossID, provider);
            result.CurrentSeason.Add(new()
            {
                Season = season.ID,
                BossID = request.Data.Params.BossID,
                BestDamage = seasonRanking?.BestDamage ?? 0,
                Rank = seasonRanking?.Rank ?? 9999,
                DeltaRank = 0,
                CharList = WorldBossCharStatsObj.FromInfo(await WorldBossManager.GetCharacterStats(request.Token.User_Id, season.ID, request.Data.Params.BossID, provider))
            });

            var bestSeason = await WorldBossManager.GetSeasonBossRank(request.Token.User_Id, season.ID, request.Data.Params.BossID, provider);
            result.BestSeason.Add(new()
            {
                Season = bestSeason?.SeasonID ?? 0,
                BossID = request.Data.Params.BossID,
                BestDamage = bestSeason?.BestDamage ?? 0,
                Rank = bestSeason?.Rank ?? 9999,
                DeltaRank = 0,
                CharList = WorldBossCharStatsObj.FromInfo(await WorldBossManager.GetBestCharacterStats(request.Token.User_Id, request.Data.Params.BossID, provider))
            });

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}