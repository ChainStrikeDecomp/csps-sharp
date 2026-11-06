using CSPS.Chat;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharUltimateTranscendence : GenericHandler<SetCharUltimateTranscendenceRequest, SetCharUltimateTranscendenceResponse>
    {
        public override async Task<AbstractResponse<SetCharUltimateTranscendenceResponse>> HandleRequest(AbstractRequest<SetCharUltimateTranscendenceRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharUltimateTranscendenceResponse();

            var playerData = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var allCharacters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);
            var playerDeck = await BattleManager.GetDefenseBattleDeck(request.Token.User_Id, provider);
            var playerDefense = playerDeck != null ? await BattleManager.GetBattlePlacements(request.Token.User_Id, playerDeck.DeckID, provider) : new();

            // check the character is owned
            var character = await CharacterManager.GetCharacterByID(request.Data.Params.CharUID, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            var characterData = CSVManager.Characters[character.ID];
            var characterGradeData = CSVManager.CharacterGrades
                .First(x => x.NaturalGrade == characterData.naturalGrade && x.CurrentGrade == characterData.currentGrade && x.AttackRange == characterData.attackRange && x.IsLegend == (characterData.legendType != 0));
            var transcendenceData = CSVManager.UltimateTranscendence.First(x => x.transLevel == (character.TranscendenceLevel + 1));

            // check grade requirements before transcending.
            if (characterData.currentGrade < 6)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character must reach 6 star rank before transcendence can proceed."
                };
            }

            // max level depends on ultimate transcendance level.
            if (character.Level != transcendenceData.minLevel)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character must reach level {transcendenceData.minLevel} before performing next ultimate transcendence."
                };
            }

            if (character.EnchantLevel < 5)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character has not reached required power-up level for transcendence."
                };
            }

            if (characterData.awakened != 1)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character must be awakened before proceeding with transcendence."
                };
            }

            if (characterData.legendType == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character must be a legendary character to proceed with ultimate transcendence."
                };
            }

            // check input characters
            foreach (var uid in request.Data.Params.UseCharUidList)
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
                        ErrorMessage = "One of the characters selected to consume is in use in your Lobby display."
                    };
                }

                if (targetCharacter.UID == playerData.Representative)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "One of the characters selected to consume is in use as your Representative."
                    };
                }

                if (targetCharacter.Locked)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "One of the characters selected to consume is locked."
                    };
                }

                if (playerDefense.Any(x => x.CharacterID == targetCharacter.UID))
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "One of the characters selected to consume is in use in the Promotional Battle Defense."
                    };
                }

                await EquipmentManager.UnequipEquipment(request.Token.User_Id, targetCharacter.UID, provider);
                await CharacterManager.UnequipCharacterCostumes(request.Token.User_Id, targetCharacter.UID, provider);

                // input characters must be EITHER Moria or a matching 6-star guardian.
                // (for Legend characters we need Legend Moria or matching Legend guardian?)
                var targetData = CSVManager.Characters[targetCharacter.ID];
                if (targetData.materialType != ItemConstants.MATERIAL_TYPE_LEGEND_AWAKEN)
                {
                    if (targetData.currentGrade != 6 || targetData.groupId != characterData.groupId)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Input character for ultimate transcendence is not a valid Legendary Moria or matching character."
                        };
                    }
                }

                await CharacterManager.RemoveCharacter(request.Token.User_Id, targetCharacter.UID, provider);
            }

            // claim input items
            var items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
            if (transcendenceData.mainMaterial.materialType != 0)
            {
                var ownedCount = items.Find(x => x.ItemId == transcendenceData.mainMaterial.materialType);
                if (ownedCount == null || ownedCount.Count < transcendenceData.mainMaterial.materialValue)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to transcend this character ({(ownedCount != null ? ownedCount.Count : 0)} / {transcendenceData.mainMaterial.materialValue})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, transcendenceData.mainMaterial.materialType, -transcendenceData.mainMaterial.materialValue, provider);
            }
            if (transcendenceData.directionMaterial[characterData.attackRange].materialType != 0)
            {
                var ownedCount = items.Find(x => x.ItemId == transcendenceData.directionMaterial[characterData.attackRange].materialType);
                if (ownedCount == null || ownedCount.Count < transcendenceData.directionMaterial[characterData.attackRange].materialValue)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to transcend this character ({(ownedCount != null ? ownedCount.Count : 0)} / {transcendenceData.directionMaterial[characterData.attackRange].materialValue})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, transcendenceData.directionMaterial[characterData.attackRange].materialType, -transcendenceData.directionMaterial[characterData.attackRange].materialValue, provider);
            }

            // claim gold
            var goldOwned = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (goldOwned < transcendenceData.goldCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to transcend this character ({goldOwned} / {transcendenceData.goldCost})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, transcendenceData.goldCost, provider);

            // update character awakening state
            await CharacterManager.AddCharacterUltimateTranscendence(request.Data.Params.CharUID, provider);

            character = await CharacterManager.GetCharacterByID(request.Data.Params.CharUID, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            result.CharObj = RequestExtension.CharacterObjFromCharacterInfo(character);

            await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.charUltimateTranscendence, result.CharObj);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}