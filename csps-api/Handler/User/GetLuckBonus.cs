using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetLuckBonus : GenericHandler<GetLuckBonusRequest, GetLuckBonusResponse>
    {
        public override async Task<AbstractResponse<GetLuckBonusResponse>> HandleRequest(AbstractRequest<GetLuckBonusRequest> request, AbstractDataProvider provider)
        {
            var result = new GetLuckBonusResponse();

            var clearedStages = (await DungeonManager.GetStageClearListByUserID(request.Token.User_Id, provider))
                .Where(x => CSVManager.DungeonChapters[CSVManager.DungeonStages[x.StageID].chapterId].type == GameConstants.CHAPTER_TYPE_NORMAL_BATTLE)
                .Count(x => x.ClearRank == GameConstants.STAGE_RANK_S);

            var clearedDungeons = (await DungeonManager.GetStageClearListByUserID(request.Token.User_Id, provider))
                .Where(x => GameConstants.CHAPTER_TYPE_DUNGEON.Contains(CSVManager.DungeonChapters[CSVManager.DungeonStages[x.StageID].chapterId].type))
                .Count(x => x.ClearRank != 0);

            var normalCronus = await CronusManager.GetBestProgress(request.Token.User_Id, 1, provider);
            var hardCronus = await CronusManager.GetBestProgress(request.Token.User_Id, 2, provider);

            result.Ranks = clearedStages * GameConstants.LUCK_BONUS_PER_S_RANK;
            result.Dungeons = clearedDungeons * GameConstants.LUCK_BONUS_PER_DUNGEON_CLEAR;
            result.Cronus = (normalCronus?.BestFloor ?? 0 * GameConstants.LUCK_BONUS_PER_CRONUS_NORMAL) + (hardCronus?.BestFloor ?? 0 * GameConstants.LUCK_BONUS_PER_CRONUS_HARD);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}