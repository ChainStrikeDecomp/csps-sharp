using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossClearInfo : GenericHandler<GetWorldBossClearInfoRequest, GetWorldBossClearInfoResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossClearInfoResponse>> HandleRequest(AbstractRequest<GetWorldBossClearInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossClearInfoResponse();

            var season = await WorldBossManager.GetMainSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no active world boss season."
                };
            }

            var ranking = await WorldBossManager.GetWorldBossClearStats(season.ID, request.Data.Params.BossID, provider);

            List<CharacterRankObj> ranks = new();
            float totalCount = ranking.Sum(x => x.Count);
            foreach (var rank in ranking)
            {
                ranks.Add(new()
                {
                    StageID = 0,
                    ID = rank.CharacterID,
                    Percent = (rank.Count / totalCount) * 100.0f
                });
            }

            result.BossList = new()
            {
                new()
                {
                    BossID = request.Data.Params.BossID,
                    GradeList = new()
                    {
                        new()
                        {
                            GradeID = request.Data.Params.GradeID,
                            CharList = ranks
                        }
                    }
                }
            };

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}