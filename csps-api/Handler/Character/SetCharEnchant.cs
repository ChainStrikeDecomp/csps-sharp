using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharEnchant : GenericHandler<SetCharEnchantRequest, SetCharEnchantResponse>
    {
        public override async Task<AbstractResponse<SetCharEnchantResponse>> HandleRequest(AbstractRequest<SetCharEnchantRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharEnchantResponse();

            var playerData = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var allCharacters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);
            var playerDeck = await BattleManager.GetDefenseBattleDeck(request.Token.User_Id, provider);
            var playerDefense = playerDeck != null ? await BattleManager.GetBattlePlacements(request.Token.User_Id, playerDeck.DeckID, provider) : new();

            var character = await CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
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

            // check the character is owned
            if (character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            // consume each provided character for enchant exp
            var totalGold = 0;
            var totalExp = 0;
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

                var targetData = CSVManager.Characters[targetCharacter.ID];
                
                if (targetData.materialType == ItemConstants.MATERIAL_TYPE_FLORA_AWAKENED)
                    totalExp += characterGradeData.enchantExp[targetData.currentGrade] * CSVManager.GameData[(GameConstants.GAME_DATA_FLORA_BONUS_EXP, 0)].value01;
                else if (targetData.materialType != ItemConstants.MATERIAL_TYPE_SKILLBOOK && targetData.materialType != ItemConstants.MATERIAL_TYPE_FOURSTAR_SKILLBOOK && targetData.materialType != ItemConstants.MATERIAL_TYPE_LEGEND_SKILLBOOK)
                    totalExp += characterGradeData.enchantExp[targetData.currentGrade];
                totalGold += characterGradeData.enchantGoldCost;

                // grant skill levels
                if (targetData.groupId == characterData.groupId 
                    || targetData.materialType == ItemConstants.MATERIAL_TYPE_SKILLBOOK 
                    || (targetData.materialType == ItemConstants.MATERIAL_TYPE_FOURSTAR_SKILLBOOK && characterData.naturalGrade <= 4))
                {
                    // get the list of skills which can be upgraded
                    var availableSkills = new List<int>();

                    for(var skillIndex = 0; skillIndex < characterData.skillIdList.Count; skillIndex++)
                    {
                        var skill = characterData.skillIdList[skillIndex];
                        if (skill == 0) continue;

                        var skillLevel = CSPSUtil.GetSkillLevel(character, skillIndex);
                        if (CSVManager.SkillData.TryGetValue((skill, skillLevel + 1), out var skillData))
                        {
                            if (skillLevel != 0
                            //&& skillData.requiredGrade < characterData.currentGrade -- this isn't correct?
                            && skillLevel < skillData.maxLevel
                            && (!skillData.isLegend || characterData.legendType != 0)
                        )
                                availableSkills.Add(skillIndex);
                        }
                    }

                    // pick randomly
                    if (availableSkills.Count > 0)
                    {
                        var selectedSkill = CSPSUtil.GetRandomItem(availableSkills, x => 1);
                        await CharacterManager.IncreaseSkillLevel(request.Data.Params.Uid, selectedSkill, provider);
                        CSPSUtil.IncreaseSkillLevel(character, selectedSkill);

                        await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                            conditionMode: QuestConstants.QUEST_CONDITION_LEVEL_UP_GUARDIAN_SKILL
                        );
                    }
                }

                await CharacterManager.RemoveCharacter(request.Token.User_Id, targetCharacter.UID, provider);
            }

            var ownedGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (ownedGold < totalGold)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to power-up this character ({ownedGold} / {totalGold})."
                };
            }

            await ItemManager.SubtractTotalGold(request.Token.User_Id, totalGold, provider);

            // determine enchant level by exp
            var totalEnchantExperience = totalExp + (character.EnchantLevel * characterGradeData.enchantExpRequired) + character.EnchantExperience;
            var totalEnchantLevel = Math.Min((int)Math.Floor(totalEnchantExperience / (float)characterGradeData.enchantExpRequired), 5);
            totalEnchantExperience -= (totalEnchantLevel * characterGradeData.enchantExpRequired);
            if (totalEnchantLevel == 5) totalEnchantExperience = 0;

            await CharacterManager.SetCharacterPowerUpExperience(request.Data.Params.Uid, totalEnchantLevel, totalEnchantExperience, provider);
            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_ENCHANT_GUARDIAN
            );

            if (characterData.currentGrade == 6 && totalEnchantLevel == 5)
            {
                await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_OPEN_RELIC
                );
            }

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

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}