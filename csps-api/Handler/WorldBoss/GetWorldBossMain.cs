using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossMain : GenericHandler<GetWorldBossMainRequest, GetWorldBossMainResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossMainResponse>> HandleRequest(AbstractRequest<GetWorldBossMainRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossMainResponse();

            var season = await WorldBossManager.GetMainSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no active world boss season."
                };
            }

            var seasonRecord = await WorldBossManager.GetSeasonRecord(request.Token.User_Id, season.ID, provider);
            var bossRecord = await WorldBossManager.GetSeasonBossRank(request.Token.User_Id, season.ID, provider);

            if (seasonRecord == null) seasonRecord = new();

            result.SeasonInfo = WorldBossSeasonObj.FromInfo(season);
            result.MyInfo = WorldBossRecordObj.FromInfo(seasonRecord, bossRecord);
            result.RankID = result.MyInfo.SeasonRecord.Rank;

            // TODO: send season rewards? track user season state
            result.SeasonResult = null;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}