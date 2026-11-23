using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class TurnWorldBoss : GenericHandler<TurnWorldBossRequest, TurnWorldBossResponse>
    {
        public override async Task<AbstractResponse<TurnWorldBossResponse>> HandleRequest(AbstractRequest<TurnWorldBossRequest> request, AbstractDataProvider provider)
        {
            var result = new TurnWorldBossResponse();

            var season = await WorldBossManager.GetMainSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no active world boss season."
                };
            }

            var bossID = request.Data.Params.StageID;
            foreach(var character in request.Data.Params.DeckInfo)
            {
                await WorldBossManager.UpdateCharacterStats(request.Token.User_Id, season.ID, bossID, request.Data.Params.DungeonUniqueKey, character, provider);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}