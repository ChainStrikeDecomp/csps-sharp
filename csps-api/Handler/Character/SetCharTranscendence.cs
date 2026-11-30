using CSPS.Chat;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharTranscendence : GenericHandler<SetCharTranscendenceRequest, SetCharTranscendenceResponse>
    {
        public override async Task<AbstractResponse<SetCharTranscendenceResponse>> HandleRequest(AbstractRequest<SetCharTranscendenceRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharTranscendenceResponse();

            var playerData = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var allCharacters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);
            var playerDeck = await BattleManager.GetDefenseBattleDeck(request.Token.User_Id, provider);
            var playerDefense = playerDeck != null ? await BattleManager.GetBattlePlacements(request.Token.User_Id, playerDeck.DeckID, provider) : new();

            // check the character is owned
            var character = await CharacterManager.GetCharacterByID(request.Data.Params.CharUid, provider);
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

            // check grade requirements before transcending.
            if (characterData.currentGrade < 6)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character must reach 6 star rank before transcendence can proceed."
                };
            }

            if (character.Level < characterData.maxLevel)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character has not reached required level {characterData.maxLevel} for transcendence."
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

            // check input characters
            foreach(var uid in request.Data.Params.UseCharUidList)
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
                if (characterData.legendType != 0)
                {
                    if (targetData.materialType != ItemConstants.MATERIAL_TYPE_LEGEND_AWAKEN)
                    {
                        if (targetData.currentGrade != 6 || targetData.groupId != characterData.groupId)
                        {
                            return new()
                            {
                                ErrorCode = ResultConstants.RESULT_ERROR,
                                ErrorMessage = $"Input character for transcendence is not a valid Legendary Moria or matching character."
                            };
                        }
                    }
                }
                else
                {
                    if (targetData.materialType != ItemConstants.MATERIAL_TYPE_AWAKEN)
                    {
                        if (targetData.currentGrade != 6 || targetData.groupId != characterData.groupId)
                        {
                            return new()
                            {
                                ErrorCode = ResultConstants.RESULT_ERROR,
                                ErrorMessage = $"Input character for transcendence is not a valid Moria or matching character."
                            };
                        }
                    }
                }

                if (targetData.groupId == characterData.groupId
                    || targetData.materialType == ItemConstants.MATERIAL_TYPE_SKILLBOOK
                    || (targetData.materialType == ItemConstants.MATERIAL_TYPE_FOURSTAR_SKILLBOOK && characterData.naturalGrade <= 4))
                {
                    // get the list of skills which can be upgraded
                    var availableSkills = new List<int>();

                    for (var skillIndex = 0; skillIndex < characterData.skillIdList.Count; skillIndex++)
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
                        await CharacterManager.IncreaseSkillLevel(request.Data.Params.CharUid, selectedSkill, provider);
                        CSPSUtil.IncreaseSkillLevel(character, selectedSkill);

                        await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                            conditionMode: QuestConstants.QUEST_CONDITION_LEVEL_UP_GUARDIAN_SKILL
                        );
                    }
                }

                await CharacterManager.RemoveCharacter(request.Token.User_Id, targetCharacter.UID, provider);
            }

            // claim input items
            var items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
            if (characterGradeData.transcendCost.materialType != 0)
            {
                var ownedCount = items.Find(x => x.ItemId == characterGradeData.transcendCost.materialType);
                if (ownedCount == null || ownedCount.Count < characterGradeData.transcendCost.materialValue)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to transcend this character ({(ownedCount != null ? ownedCount.Count : 0)} / {characterGradeData.transcendCost.materialValue})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, characterGradeData.transcendCost.materialType, -characterGradeData.transcendCost.materialValue, provider);
            }

            // claim souls for legend transcend
            if (characterData.legendType != 0 && characterGradeData.legendTranscendSoulCost != 0)
            {
                var ownedCount = await ItemManager.GetGoodsCountByType(request.Token.User_Id, ItemConstants.GOODS_SOUL_STONE, provider);
                if (ownedCount < characterGradeData.legendTranscendSoulCost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to transcend this character ({ownedCount} / {characterGradeData.legendTranscendSoulCost})."
                    };
                }
                await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_SOUL_STONE, -1 * characterGradeData.legendTranscendSoulCost, provider);
            }

            // claim gold
            var goldOwned = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (goldOwned < characterGradeData.transcendGoldCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to transcend this character ({goldOwned} / {characterGradeData.transcendGoldCost})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, characterGradeData.transcendGoldCost, provider);

            // update character awakening state
            var nextTable = characterData.upgradeId;
            await CharacterManager.SetCharacterAwakened(request.Data.Params.CharUid, nextTable, provider);

            character = await CharacterManager.GetCharacterByID(request.Data.Params.CharUid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            result.CharObj = RequestExtension.CharacterObjFromCharacterInfo(character);

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_TRANSCEND_GUARDIAN, conditionType: characterData.attackRange, includeEmptyType: true
            );
            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_OPEN_RELIC
            );

            if (characterData.maxLevel == 40)
            {
                await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.CharTranscend, result.CharObj);
            }
            else
            {
                await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.CharTranscendTwo, result.CharObj);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}