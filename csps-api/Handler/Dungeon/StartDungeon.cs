using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class StartDungeon : GenericHandler<StartDungeonRequest, StartDungeonResponse>
    {
        public override async Task<AbstractResponse<StartDungeonResponse>> HandleRequest(AbstractRequest<StartDungeonRequest> request, AbstractDataProvider provider)
        {
            if (!CSVManager.DungeonStages.ContainsKey(request.Data.Params.StageId))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"The server does not contain data for a dungeon with ID {request.Data.Params.StageId}."
                };
            }

            // check character ownership
            var playerCharacters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);
            if (request.Data.Params.CharUidList.Any(x => !playerCharacters.Exists(y => y.UID == x))) 
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Current player does not own characters selected for dungeon."
                };
            }

            // check friend ownership
            if (request.Data.Params.FriendCharUid != 0)
            {
                if (!await UserManager.AreUsersFriends(request.Token.User_Id, request.Data.Params.FriendUserId, provider))
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Attempted to use a representative of a user which you are not friends with."
                    };
                }

                var friendCharacters = await CharacterManager.GetCharacters(request.Data.Params.FriendUserId, provider);
                if (!friendCharacters.Exists(y => y.UID == request.Data.Params.FriendCharUid))
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Attempted to use a representative which is not owned by your friend."
                    };
                }

                await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_USE_FRIEND_GUARDIAN
                );
            }

            // remove tickets to enter the dungeon.
            var stageDetails = CSVManager.DungeonStages[request.Data.Params.StageId];
            var chapterDetails = CSVManager.DungeonChapters[stageDetails.chapterId];
            var ticketCount = await ItemManager.GetGoodsCountByType(request.Token.User_Id, stageDetails.ticketType, provider);

            if (ticketCount < stageDetails.ticketValue)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not have enough tickets to access this dungeon ({ticketCount} / {stageDetails.ticketValue})."
                };
            }
            await ItemManager.UpdateGoods(request.Token.User_Id, stageDetails.ticketType, -stageDetails.ticketValue, provider);

            // check entry limits
            var limitDetail = CSVManager.DungeonLimits.FirstOrDefault(x => x.id == chapterDetails.limitId);
            if (limitDetail != null)
            {
                var dungeonLimit = await DungeonManager.GetDungeonLimit(request.Token.User_Id, chapterDetails.limitId, provider);
                if (dungeonLimit != null)
                {
                    if (dungeonLimit.EntryCount >= limitDetail.entries)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_RESTART,
                            ErrorMessage = $"All entries for the requested dungeon have been used up ({dungeonLimit.EntryCount} / {limitDetail.entries})."
                        };
                    }
                }
                // consume dungeon entry
                await DungeonManager.UpdateDungeonLimitEntryCount(request.Token.User_Id, chapterDetails.limitId, provider);
            }

                

            // get the best clear stats for this dungeon.
            var clearDetails = await DungeonManager.CreateNewDungeonAttempt(request.Token.User_Id, request.Data.Params.StageId, request.Data.Params.FriendUserId != 0, provider);
            var progressDetails = await DungeonManager.GetStageProgressInfo(clearDetails.DungeonUniqueKey, provider);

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

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_ENTER_STAGE, conditionType: request.Data.Params.StageId
            );

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = result
            };
        }
    }
}