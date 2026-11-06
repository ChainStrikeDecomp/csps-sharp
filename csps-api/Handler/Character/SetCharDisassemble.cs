using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharDisassemble : GenericHandler<SetCharDisassembleRequest, SetCharDisassembleResponse>
    {
        public override async Task<AbstractResponse<SetCharDisassembleResponse>> HandleRequest(AbstractRequest<SetCharDisassembleRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharDisassembleResponse();

            var playerData = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var allCharacters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);
            var playerDeck = await BattleManager.GetDefenseBattleDeck(request.Token.User_Id, provider);
            var playerDefense = playerDeck != null ? await BattleManager.GetBattlePlacements(request.Token.User_Id, playerDeck.DeckID, provider) : new();

            var totalStones = 0;
            var totalGold = 0;
            foreach (var uid in request.Data.Params.MaterialCharUidList)
            {
                var targetCharacter = allCharacters.FirstOrDefault(x => x.UID == uid);
                if (targetCharacter == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Character with ID {uid} is not owned by current player."
                    };
                }

                if (targetCharacter.LobbyAssignment != 0)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "One of the characters selected to sell is in use in your Lobby display."
                    };
                }

                if (targetCharacter.UID == playerData.Representative)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "One of the characters selected to sell is in use as your Representative."
                    };
                }

                if (targetCharacter.Locked)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "One of the characters selected to sell is locked."
                    };
                }

                if (playerDefense.Any(x => x.CharacterID == targetCharacter.UID))
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "One of the characters selected to sell is in use in the Promotional Battle Defense."
                    };
                }

                await EquipmentManager.UnequipEquipment(request.Token.User_Id, targetCharacter.UID, provider);
                await CharacterManager.UnequipCharacterCostumes(request.Token.User_Id, targetCharacter.UID, provider);

                var characterData = CSVManager.Characters[targetCharacter.ID];
                var characterGradeData = CSVManager.CharacterGrades
                    .First(x => x.NaturalGrade == characterData.naturalGrade && x.CurrentGrade == characterData.currentGrade && x.AttackRange == characterData.attackRange && x.IsLegend == (characterData.legendType != 0));
                totalStones += characterData.conversionStones;
                totalGold += characterGradeData.conversionGoldCost;

                await CharacterManager.RemoveCharacter(request.Token.User_Id, targetCharacter.UID, provider);
            }

            var ownedGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (ownedGold < totalGold)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to convert this character ({ownedGold} / {totalGold})."
                };
            }

            await ItemManager.SubtractTotalGold(request.Token.User_Id, totalGold, provider);
            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_SOUL_STONE, totalStones, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}