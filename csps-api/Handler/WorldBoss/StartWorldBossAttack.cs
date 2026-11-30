using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class StartWorldBossAttack : GenericHandler<StartWorldBossAttackRequest, StartWorldBossAttackResponse>
    {
        public override async Task<AbstractResponse<StartWorldBossAttackResponse>> HandleRequest(AbstractRequest<StartWorldBossAttackRequest> request, AbstractDataProvider provider)
        {
            if (!CSVManager.DungeonStages.ContainsKey(request.Data.Params.StageID))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"The server does not contain data for a dungeon with ID {request.Data.Params.StageID}."
                };
            }

            var season = await WorldBossManager.GetAttackSeason(request.Data.Params.Season, provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no active world boss attack season."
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

            // remove tickets to enter the dungeon.
            var stageDetails = CSVManager.DungeonStages[request.Data.Params.StageID];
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
            var attempt = await DungeonManager.CreateNewDungeonAttempt(request.Token.User_Id, request.Data.Params.StageID, false, provider);
            await WorldBossManager.EnsureSeasonAttackRecord(request.Token.User_Id, season.Id, provider);
            var bestDamage = await WorldBossManager.GetSeasonAttackRecord(request.Token.User_Id, season.Id, provider);

            var result = new StartWorldBossAttackResponse()
            {
                DungeonUniqueKey = attempt.DungeonUniqueKey,
                BestDamage = bestDamage?.BestDamage ?? 0
            };

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_ENTER_STAGE, conditionType: request.Data.Params.StageID
            );

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}