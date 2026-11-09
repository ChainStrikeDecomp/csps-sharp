using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Linq;

namespace CSPS.Handler
{
    public class GetStageClearList : GenericHandler<GetStageClearListRequest, GetStageClearListResponse>
    {
        public override async Task<AbstractResponse<GetStageClearListResponse>> HandleRequest(AbstractRequest<GetStageClearListRequest> request, AbstractDataProvider provider)
        {
            var targetUser = request.Data.Params.UserID == 0 ? request.Token.User_Id : request.Data.Params.UserID;

            var clearedStages = await DungeonManager.GetStageClearListWithProgressByUserID(targetUser, provider);
            foreach(var stage in clearedStages)
            {
                var stageDetails = CSVManager.DungeonStages[stage.StageID];
                var chapterDetails = CSVManager.DungeonChapters[stageDetails.chapterId];
                stage.StageGrade = chapterDetails.grade;
                stage.ChapterID = stageDetails.chapterId;
                stage.RankRewardItemID = stageDetails.rankMissionId;
                stage.FirstClearReward = stageDetails.clearMissionId;
            }

            // the number of stages which can be returned is small enough to filter here after retrieving
            if (request.Data.Params.StageGrade != 0)
            {
                clearedStages = clearedStages.Where(x => x.StageGrade == request.Data.Params.StageGrade).ToList();
            }

            var userDetail = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    StageClearList = clearedStages,
                    IsOpenAwakenDungeon = userDetail.AwakenDungeonOpen // TODO
                }
            };
        }
    }
}