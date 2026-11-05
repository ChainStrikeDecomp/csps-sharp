using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class StartBattleRank : GenericHandler<StartBattleRankRequest, StartBattleRankResponse>
    {
        public override async Task<AbstractResponse<StartBattleRankResponse>> HandleRequest(AbstractRequest<StartBattleRankRequest> request, AbstractDataProvider provider)
        {
            var result = new StartBattleRankResponse();

            var season = (await BattleManager.GetActiveBattleSeasons(provider)).First(x => x.ID == 2);
            await BattleManager.EnsurePlayerBattleData(request.Token.User_Id, season.Idx, provider);
            await BattleManager.EnsurePlayerBattleData(request.Data.Params.DefenseID, season.Idx, provider);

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

            // get starting stats
            var offenseStats = await BattleManager.GetBattleRankProgressInfo(request.Token.User_Id, season.Idx, provider);
            if (offenseStats == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "Player PVP stats do not exist."
                };
            }

            var defenseStats = await BattleManager.GetBattleRankProgressInfo(request.Data.Params.DefenseID, season.Idx, provider);
            if (defenseStats == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "Opponent PVP stats do not exist."
                };
            }

            // get defense character equipments
            result.DefenseCharEquipmentList = new();
            foreach(var character in request.Data.Params.DefenseCharUidList)
            {
                result.DefenseCharEquipmentList[character] = await EquipmentManager.GetEquipmentByCharacterID(character, provider);
                foreach(var equip in result.DefenseCharEquipmentList[character])
                {
                    equip.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equip.UID, provider));
                }
            }

            // claim tickets
            var pvpChapter = CSVManager.DungeonChapters.Values.FirstOrDefault(x => x.type == 4);
            if (pvpChapter == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "No valid PVP stage could be found."
                };
            }

            var pvpStage = CSVManager.DungeonStages.Values.FirstOrDefault(x => x.chapterId == pvpChapter.id && x.stageType == 3);
            if (pvpStage == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "No valid PVP stage could be found."
                };
            }

            var ticketCount = await ItemManager.GetGoodsCountByType(request.Token.User_Id, pvpStage.ticketType, provider);
            if (ticketCount < pvpStage.ticketValue)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not have enough tickets to fight in the Promotional Battle ({ticketCount} / {pvpStage.ticketValue})."
                };
            }
            await ItemManager.UpdateGoods(request.Token.User_Id, pvpStage.ticketType, -pvpStage.ticketValue, provider);

            // create defense log for revenge. this is done here because the EndBattleRank call doesn't pass any character lists.
            await BattleManager.CreateDefenseLog(
                season.Idx, request.Token.User_Id, request.Data.Params.DefenseID, offenseStats.Score, defenseStats.Score, 
                request.Data.Params.CharUidList, request.Data.Params.DefenseCharUidList, provider
            );

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_ENTER_STAGE, conditionType: pvpStage.id
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}