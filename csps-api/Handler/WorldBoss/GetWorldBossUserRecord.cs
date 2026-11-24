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
            if (seasonRanking != null)
            {
                result.CurrentSeason.Add(new()
                {
                    Season = season.ID,
                    BossID = request.Data.Params.BossID,
                    BestDamage = seasonRanking.BestDamage,
                    Rank = seasonRanking.Rank,
                    DeltaRank = 0,
                    CharList = WorldBossCharStatsObj.FromInfo(await WorldBossManager.GetCharacterStats(request.Token.User_Id, season.ID, request.Data.Params.BossID, provider))
                });
            }
            else
            {
                result.CurrentSeason.Add(new()
                {
                    Season = 0,
                    BossID = 0,
                    BestDamage = 0,
                    Rank = 0,
                    DeltaRank = 0,
                    CharList = new()
                });
            }
            
            var bestSeason = await WorldBossManager.GetBestSeasonBossRank(request.Token.User_Id, request.Data.Params.BossID, provider);
            if (bestSeason != null)
            {
                result.BestSeason.Add(new()
                {
                    Season = bestSeason.SeasonID,
                    BossID = request.Data.Params.BossID,
                    BestDamage = bestSeason.BestDamage,
                    Rank = bestSeason.Rank,
                    DeltaRank = 0,
                    CharList = WorldBossCharStatsObj.FromInfo(await WorldBossManager.GetBestCharacterStats(request.Token.User_Id, request.Data.Params.BossID, provider))
                });
            }
            else
            {
                result.BestSeason.Add(new()
                {
                    Season = 0,
                    BossID = 0,
                    BestDamage = 0,
                    Rank = 0,
                    DeltaRank = 0,
                    CharList = new()
                });
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}