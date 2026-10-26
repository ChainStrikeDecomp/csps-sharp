using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CronusClearInfo : GenericHandler<CronusClearInfoRequest, CronusClearInfoResponse>
    {
        public override async Task<AbstractResponse<CronusClearInfoResponse>> HandleRequest(AbstractRequest<CronusClearInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new CronusClearInfoResponse();

            var season = await CronusManager.GetCurrentSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "The server does not have a season set up for Forgotten Tower."
                };
            }

            var ranking = await CronusManager.GetStageRank(request.Data.Params.StageID, provider);
            float totalCount = ranking.Sum(x => x.Count);

            result.CharacterRankList = new();
            foreach(var rank in ranking)
            {
                result.CharacterRankList.Add(new()
                {
                    StageID = request.Data.Params.StageID,
                    ID = rank.CharacterID,
                    Percent = (rank.Count / totalCount) * 100.0f
                });
            }

            var stageData = await CronusManager.GetHiddenStageProgress(request.Token.User_Id, season.ID, provider);
            result.CronusSeasonHiddenList = CronusSeasonHiddenObj.FromInfo(await CronusManager.GetStageCredit(season.ID, request.Data.Params.StageID, provider), stageData);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}