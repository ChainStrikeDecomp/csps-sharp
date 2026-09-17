using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class StartDungeon : GenericHandler<StartDungeonRequest, StartDungeonResponse>
    {
        public override AbstractResponse<StartDungeonResponse> HandleRequest(AbstractRequest<StartDungeonRequest> request, AbstractDataProvider provider)
        {
            if (!CSVManager.DungeonStages.ContainsKey(request.Data.Params.StageId))
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                };
            }

            // check character ownership
            var playerCharacters = CharacterManager.GetCharacters(request.Token.User_Id, provider);
            if (request.Data.Params.CharUidList.Any(x => !playerCharacters.Exists(y => y.UID == x))) 
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                };
            }

            // check friend ownership
            if (request.Data.Params.FriendCharUid != 0)
            {
                if (!UserManager.AreUsersFriends(request.Token.User_Id, request.Data.Params.FriendUserId, provider))
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                    };
                }

                var friendCharacters = CharacterManager.GetCharacters(request.Data.Params.FriendUserId, provider);
                if (!friendCharacters.Exists(y => y.UID == request.Data.Params.FriendCharUid))
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                    };
                }
            }

            // remove tickets to enter the dungeon.
            var stageDetails = CSVManager.DungeonStages[request.Data.Params.StageId];
            var chapterDetails = CSVManager.DungeonChapters[stageDetails.chapterId];
            var ticketCount = ItemManager.GetGoodsCountByType(request.Token.User_Id, stageDetails.ticketType, provider);

            if (ticketCount < stageDetails.ticketValue)
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.DUNGEON_ENTER_PURCHASE_COUNT_LACK
                };
            }
            ItemManager.UpdateGoods(request.Token.User_Id, stageDetails.ticketType, -stageDetails.ticketValue, provider);

            // get the best clear stats for this dungeon.
            var clearDetails = DungeonManager.CreateNewDungeonAttempt(request.Token.User_Id, request.Data.Params.StageId, request.Data.Params.FriendUserId != 0, provider);
            var progressDetails = DungeonManager.GetStageProgressInfo(clearDetails.DungeonUniqueKey, provider);

            var result = new StartDungeonResponse()
            {
                DungeonStageInfo = new()
                {
                    DungeonUniqueKey = clearDetails.DungeonUniqueKey,
                    ChapterId = stageDetails.chapterId,
                    StageId = request.Data.Params.StageId,
                    StageGrade = chapterDetails.grade,
                    BestTurnCount = clearDetails.BestTurnCount,
                    ClearRank = clearDetails.ClearRank,
                    BestClearTime = clearDetails.BestClearTime,
                    StartTime = (int)progressDetails.StartTime,
                    EndTime = (int)progressDetails.EndTime
                }
            };
            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}