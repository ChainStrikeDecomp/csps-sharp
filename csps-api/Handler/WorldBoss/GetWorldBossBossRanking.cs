using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossBossRanking : GenericHandler<GetWorldBossBossRankingRequest, GetWorldBossBossRankingResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossBossRankingResponse>> HandleRequest(AbstractRequest<GetWorldBossBossRankingRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossBossRankingResponse();

            var season = await WorldBossManager.GetMainSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no active world boss season."
                };
            }

            var bossRanking = await WorldBossManager.GetSeasonBossRank(request.Token.User_Id, season.ID, request.Data.Params.BossID, provider);
            if (bossRanking == null)
            {
                bossRanking = new()
                {
                    SeasonID = season.ID,
                    BestDamage = 0,
                    BossID = request.Data.Params.BossID,
                    UserID = request.Token.User_Id,
                    Rank = 9999
                };
            }

            result.BossList = new()
            {
                new()
                {
                    BossID = request.Data.Params.BossID,
                    MyInfo = new()
                    {
                        BestDamage = bossRanking.BestDamage,
                        Rank = bossRanking.Rank
                    },
                    RankList = new()
                }
            };

            var userRanking = await WorldBossManager.GetSeasonBossRankLeaderboard(season.ID, request.Data.Params.BossID, provider);
            result.BossList[0].RankList = WorldBossPlayerRankObj.FromInfo(userRanking);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}