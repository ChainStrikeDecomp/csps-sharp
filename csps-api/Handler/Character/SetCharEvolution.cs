using CSPS.Chat;
using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharEvolution : GenericHandler<SetCharEvolutionRequest, SetCharEvolutionResponse>
    {
        public override async Task<AbstractResponse<SetCharEvolutionResponse>> HandleRequest(AbstractRequest<SetCharEvolutionRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharEvolutionResponse();

            // check the character is owned
            var character = await CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            // determine the evolution items required
            var characterData = CSVManager.Characters[character.ID];
            var gradeData = CSVManager.CharacterGrades
                .First(x => x.NaturalGrade == characterData.naturalGrade && x.CurrentGrade == characterData.currentGrade && x.AttackRange == characterData.attackRange && x.IsLegend == (characterData.legendType != 0));

            // check level, grade, and enchant requirements before evolving.
            if (character.Level < characterData.maxLevel)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character has not reached required level {characterData.maxLevel} for evolution."
                };
            }

            if (character.EnchantLevel < 5)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character has not reached required power-up level for evolution."
                };
            }

            if (characterData.currentGrade >= 6)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character has already reached the maximum grade and cannot evolve again."
                };
            }

            // claim input items
            var items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
            foreach(var material in gradeData.evolutionCost)
            {
                var ownedCount = items.Find(x => x.ItemId == material.materialType);
                if (ownedCount == null || ownedCount.Count < material.materialValue)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to evolve this character ({(ownedCount != null ? ownedCount.Count : 0)} / {material.materialValue})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, material.materialType, -material.materialValue, provider);
            }

            // claim gold
            var goldOwned = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (goldOwned < gradeData.evolutionGoldCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to level up this character ({goldOwned} / {gradeData.evolutionGoldCost})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, gradeData.evolutionGoldCost, provider);

            // update character evolution
            var nextTable = characterData.upgradeId;
            await CharacterManager.SetCharacterEvolved(request.Data.Params.Uid, nextTable, provider);

            character = await CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            result.Char = RequestExtension.CharacterObjFromCharacterInfo(character);

            // we grant a Flora 1 star below after evolution.
            var flora = CSVManager.Characters.Values.First(
                x => x.groupId == GameConstants.FLORA_GROUP_ID 
                && x.currentGrade == characterData.currentGrade 
                && x.transcendance == 0 
                && x.awakened == 0
            );
            var rewardData = await UserManager.GrantReward(request.Token.User_Id, new() { value = 1, type = ItemConstants.GOODS_CHAR, output = flora.id }, provider);
            if (rewardData == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Not enough character slots to grant evolution reward."
                };
            }
            result.EvoRewardItemObj = new()
            {
                RewardId = 0,
                ItemType = ItemConstants.GOODS_CHAR,
                ItemId = flora.id,
                ItemIndex = 0,
                RewardItemObjList = rewardData
            };

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_EVOLVE_GUARDIAN
            );

            if (characterData.currentGrade + 1 >= 6)
            {
                await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.CharEvolution, result.Char);
                await UserManager.OpenAwakenDungeon(request.Token.User_Id, provider);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}