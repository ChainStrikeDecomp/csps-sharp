using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class DungeonClearInfo : GenericHandler<DungeonClearInfoRequest, DungeonClearInfoResponse>
    {
        public override async Task<AbstractResponse<DungeonClearInfoResponse>> HandleRequest(AbstractRequest<DungeonClearInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new DungeonClearInfoResponse();

            var ranking = await DungeonManager.GetStageRank(request.Data.Params.StageID, provider);
            float totalCount = ranking.Sum(x => x.Count);

            result.CharacterRankList = new();
            foreach (var rank in ranking)
            {
                result.CharacterRankList.Add(new()
                {
                    StageID = request.Data.Params.StageID,
                    ID = rank.CharacterID,
                    Percent = (rank.Count / totalCount) * 100.0f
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