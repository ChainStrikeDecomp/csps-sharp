using CSPS.Data.CSV;
using CSPS.Shared;
using Microsoft.Extensions.Logging;

namespace CSPS.Manager
{
    public class CSVManager
    {
        private static Dictionary<int, GoodsData> _goods = null;
        public static Dictionary<int, GoodsData> Goods
        {
            get
            {
                if (_goods == null)
                {
                    _goods = new();
                    var content = LoadCSV("Bundles/goods.txt");
                    foreach (var item in content)
                    {
                        _goods[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            name = item[1],
                            purchasePrice = int.Parse(item[6])
                        };
                    }
                }
                return _goods;
            }
        }

        private static Dictionary<int, LevelUpItemData> _lvlItems = null;
        public static Dictionary<int, LevelUpItemData> LevelUpItems
        {
            get
            {
                if (_lvlItems == null)
                {
                    _lvlItems = new();
                    var content = LoadCSV("Bundles/item_lvup_material.txt");
                    foreach (var item in content)
                    {
                        _lvlItems[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            goldCost = int.Parse(item[1]),
                            expGained = int.Parse(item[2])
                        };
                    }
                }
                return _lvlItems;
            }
        }

        private static List<TutorialData> _tutorials = null;
        public static List<TutorialData> Tutorials
        {
            get
            {
                if (_tutorials == null)
                {
                    _tutorials = new();
                    var content = LoadCSV("Bundles/tutorial.txt");
                    foreach (var item in content)
                    {
                        _tutorials.Add(new()
                        {
                            id = int.Parse(item[0]),
                            order = int.Parse(item[1]),
                            rewardID = int.Parse(item[2]),
                            isRepeat = int.Parse(item[3]) != 0
                        });
                    }
                }
                return _tutorials;
            }
        }

        private static List<RewardData> _rewards = null;
        public static List<RewardData> Rewards
        {
            get
            {
                if (_rewards == null)
                {
                    _rewards = new();
                    var content = LoadCSV("Bundles/reward.txt");
                    foreach (var item in content)
                    {
                        _rewards.Add(new()
                        {
                            id = int.Parse(item[0]),
                            type = int.Parse(item[1]),
                            output = int.Parse(item[2]),
                            value = int.Parse(item[3]),
                            weight = int.Parse(item[4])
                        });
                    }
                }
                return _rewards;
            }
        }

        private static List<PackageData> _packages = null;
        public static List<PackageData> Packages
        {
            get
            {
                if (_packages == null)
                {
                    _packages = new();
                    var content = LoadCSV("Bundles/package.txt");
                    foreach (var item in content)
                    {
                        _packages.Add(new()
                        {
                            id = int.Parse(item[0]),
                            rewardId = int.Parse(item[1]),
                            rewardValue = int.Parse(item[2]),
                            quantity = int.Parse(item[3]),
                            randomBoxId = int.Parse(item[6])
                        });
                    }
                }
                return _packages;
            }
        }

        private static Dictionary<int, CharacterData> _characters = null;
        public static Dictionary<int, CharacterData> Characters
        {
            get
            {
                if (_characters == null)
                {
                    _characters = new();
                    var content = LoadCSV("Bundles/char.txt");
                    foreach (var item in content)
                    {
                        _characters[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            naturalGrade = int.Parse(item[2]),
                            currentGrade = int.Parse(item[3]),
                            attackRange = int.Parse(item[4]),
                            transcendance = int.Parse(item[5]),
                            awakened = int.Parse(item[6]),
                            legendType = int.Parse(item[7]),
                            maxLevel = int.Parse(item[8]),
                            leaderSkillId = int.Parse(item[17]),
                            upgradeId = int.Parse(item[27]),
                            groupId = int.Parse(item[28]),
                            materialType = int.Parse(item[31]),
                            conversionStones = int.Parse(item[36]),
                            skillIdList = new()
                            {
                                int.Parse(item[18]),
                                int.Parse(item[19]),
                                int.Parse(item[20]),
                                int.Parse(item[21]),
                                int.Parse(item[22]),
                                int.Parse(item[23]),
                                int.Parse(item[24])
                            }
                        };
                    }
                }
                return _characters;
            }
        }

        private static Dictionary<int, GuardianMissionRewardData> _guardianMissionRewards = null;
        public static Dictionary<int, GuardianMissionRewardData> GuardianMissionRewards
        {
            get
            {
                if (_guardianMissionRewards == null)
                {
                    _guardianMissionRewards = new();
                    var content = LoadCSV("Bundles/guardian_mission_reward.txt");
                    foreach (var item in content)
                    {
                        _guardianMissionRewards[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            setID = int.Parse(item[1]),
                            groupID = int.Parse(item[2]),
                            rewardID = int.Parse(item[5]),
                            rewardPoint = int.Parse(item[6])
                        };
                    }
                }
                return _guardianMissionRewards;
            }
        }

        private static List<GuardianMissionData> _guardianMissions = null;
        public static List<GuardianMissionData> GuardianMissions
        {
            get
            {
                if (_guardianMissions == null)
                {
                    _guardianMissions = new();
                    var content = LoadCSV("Bundles/guardian_mission.txt");
                    foreach (var item in content)
                    {
                        _guardianMissions.Add(new()
                        {
                            id = int.Parse(item[0]),
                            setID = int.Parse(item[1]),
                            openDay = int.Parse(item[2]),
                            openCondition = int.Parse(item[5]),
                            openValue = int.Parse(item[6]),
                            conditionMode = int.Parse(item[7]),
                            conditionType = int.Parse(item[8]),
                            conditionValue = int.Parse(item[9]),
                            rewardID = int.Parse(item[10]),
                            rewardPoint = int.Parse(item[11])
                        });
                    }
                }
                return _guardianMissions;
            }
        }

        private static List<QuestData> _dailyQuests = null;
        public static List<QuestData> DailyQuests
        {
            get
            {
                if (_dailyQuests == null)
                {
                    _dailyQuests = new();
                    var content = LoadCSV("Bundles/quest_limited.txt");
                    foreach (var item in content)
                    {
                        _dailyQuests.Add(new()
                        {
                            id = int.Parse(item[0]),
                            type = QuestConstants.QUEST_TYPE_DAILY,
                            conditionMode = int.Parse(item[8]),
                            conditionType = int.Parse(item[9]),
                            conditionValue = int.Parse(item[10]),
                            rewardId = int.Parse(item[12]),
                            unlockType = (QuestData.UnlockType)int.Parse(item[4]),
                            unlockRequirement = int.Parse(item[5])
                        });
                    }
                }
                return _dailyQuests;
            }
        }

        private static List<QuestData> _mainQuests = null;
        public static List<QuestData> MainQuests
        {
            get
            {
                if (_mainQuests == null)
                {
                    _mainQuests = new();
                    var content = LoadCSV("Bundles/quest_main.txt");
                    foreach (var item in content)
                    {
                        _mainQuests.Add(new()
                        {
                            id = int.Parse(item[0]),
                            group = int.Parse(item[1]),
                            unlockType = QuestData.UnlockType.CLEAR_PREV,
                            unlockRequirement = int.Parse(item[2]),
                            type = QuestConstants.QUEST_TYPE_MAIN,
                            conditionMode = int.Parse(item[9]),
                            conditionType = int.Parse(item[10]),
                            conditionValue = int.Parse(item[12]),
                            rewardId = int.Parse(item[13])
                        });
                    }
                }
                return _mainQuests;
            }
        }

        private static List<QuestData> _trainingQuests = null;
        public static List<QuestData> TrainingQuests
        {
            get
            {
                if (_trainingQuests == null)
                {
                    _trainingQuests = new();
                    var content = LoadCSV("Bundles/training_mission.txt");
                    foreach (var item in content)
                    {
                        _trainingQuests.Add(new()
                        {
                            id = int.Parse(item[0]),
                            group = int.Parse(item[1]),
                            type = QuestConstants.QUEST_TYPE_TRAINING_MISSION,
                            conditionMode = int.Parse(item[7]),
                            conditionType = int.Parse(item[8]),
                            conditionValue = int.Parse(item[9]),
                            rewardId = int.Parse(item[10]),
                            unlockType = (QuestData.UnlockType)int.Parse(item[5]),
                            unlockRequirement = int.Parse(item[6])
                        });
                    }
                }
                return _trainingQuests;
            }
        }

        private static List<QuestData> _achievements = null;
        public static List<QuestData> AchievementQuests
        {
            get
            {
                if (_achievements == null)
                {
                    _achievements = new();
                    var content = LoadCSV("Bundles/quest_achievement.txt");
                    foreach (var item in content)
                    {
                        _achievements.Add(new()
                        {
                            id = int.Parse(item[0]),
                            group = int.Parse(item[3]),
                            type = QuestConstants.QUEST_TYPE_ACHIEVEMENT,
                            conditionMode = int.Parse(item[10]),
                            conditionType = int.Parse(item[11]),
                            conditionValue = int.Parse(item[12]),
                            rewardId = int.Parse(item[14]),
                            unlockType = QuestData.UnlockType.ALWAYS
                        });
                    }
                }
                return _achievements;
            }
        }

        private static List<SpecialMissionData> _specialMissions = null;
        public static List<SpecialMissionData> SpecialMissions
        {
            get
            {
                if (_specialMissions == null)
                {
                    _specialMissions = new();
                    var content = LoadCSV("Bundles/special_mission.txt");
                    foreach (var item in content)
                    {
                        _specialMissions.Add(new()
                        {
                            id = int.Parse(item[0]),
                            clearValue = int.Parse(item[1]),
                            rewardId = int.Parse(item[6]),
                            packageId = int.Parse(item[7]),
                            day = int.Parse(item[9])
                        });
                    }
                }
                return _specialMissions;
            }
        }

        private static Dictionary<int, EquipmentData> _equipment = null;
        private static List<EquipmentData.OptionRateData> _equipmentOptionRates = null;
        private static List<EquipmentData.OptionData> _equipmentOptions = null;
        public static Dictionary<int, EquipmentData> Equipment
        {
            get
            {
                if (_equipment == null)
                {
                    _equipment = new();
                    var content = LoadCSV("Bundles/equipment_main.txt");
                    foreach (var item in content)
                    {
                        _equipment[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            grade = int.Parse(item[1]),
                            slot = int.Parse(item[2]),
                            set = int.Parse(item[5]),
                            mainStat = int.Parse(item[6]),
                            mainValue = int.Parse(item[7]),
                            prefixRate = int.Parse(item[8]),
                            optionRateId = int.Parse(item[9]),
                            optionId = int.Parse(item[10]),
                            enchantId = int.Parse(item[11]),
                            awakenId = int.Parse(item[12]),
                            disassemble = int.Parse(item[13]),
                            skillId = int.Parse(item[14]),
                            type = int.Parse(item[15])
                        };
                    }

                    _equipmentOptionRates = new();
                    content = LoadCSV("Bundles/equipment_option_count.txt");
                    foreach (var item in content)
                    {
                        _equipmentOptionRates.Add(new()
                        {
                            id = int.Parse(item[0]),
                            count = int.Parse(item[1]),
                            weight = int.Parse(item[2]),
                            sellValue = int.Parse(item[3]),
                        });
                    }

                    _equipmentOptions = new();
                    content = LoadCSV("Bundles/equipment_option.txt");
                    foreach (var item in content)
                    {
                        _equipmentOptions.Add(new()
                        {
                            id = int.Parse(item[0]),
                            target = int.Parse(item[1]),
                            min = int.Parse(item[2]),
                            max = int.Parse(item[3])
                        });
                    }
                }
                return _equipment;
            }
        }
        public static List<EquipmentData.OptionRateData> EquipmentOptionRates => _equipmentOptionRates;
        public static List<EquipmentData.OptionData> EquipmentOptions => _equipmentOptions;

        private static Dictionary<(int, int), EquipmentGradeData> _equipmentGrades = null;
        public static Dictionary<(int, int), EquipmentGradeData> EquipmentGrades
        {
            get
            {
                if (_equipmentGrades == null)
                {
                    _equipmentGrades = new();
                    var content = LoadCSV("Bundles/equipment_grade.txt");
                    foreach (var item in content)
                    {
                        var nextData = new EquipmentGradeData()
                        {
                            id = int.Parse(item[0]),
                            enchantLevel = int.Parse(item[1]),
                            upgradeChance = int.Parse(item[2]),
                            enchantCost = int.Parse(item[3]),
                            maxLevel = int.Parse(item[4]),
                            uninstallCost = new()
                            {
                                int.Parse(item[5]), int.Parse(item[6]), int.Parse(item[7]),
                                int.Parse(item[8]), int.Parse(item[9])
                            },
                            sellValue = int.Parse(item[10]),
                            disassembleCost = new()
                            {
                                int.Parse(item[11]), int.Parse(item[12]), int.Parse(item[13]),
                                int.Parse(item[14]), int.Parse(item[15])
                            },
                            disassembleValue = new()
                            {
                                int.Parse(item[19]), int.Parse(item[20]), int.Parse(item[21]),
                                int.Parse(item[22]), int.Parse(item[23])
                            },
                            awakenCost = new()
                            {
                                materialType = int.Parse(item[17]),
                                materialValue = int.Parse(item[16])
                            },
                            upgradeBoost = int.Parse(item[24])
                        };

                        _equipmentGrades[(nextData.id, nextData.enchantLevel)] = nextData;
                    }
                }
                return _equipmentGrades;
            }
        }

        private static Dictionary<(int, int), EquipmentSetData> _equipmentSets = null;
        public static Dictionary<(int, int), EquipmentSetData> EquipmentSets
        {
            get
            {
                if (_equipmentSets == null)
                {
                    _equipmentSets = new();
                    var content = LoadCSV("Bundles/equipment_set.txt");
                    foreach (var item in content)
                    {
                        var nextData = new EquipmentSetData()
                        {
                            set = int.Parse(item[0]),
                            count = int.Parse(item[1]),
                            sellValues = new[] { int.Parse(item[5]), int.Parse(item[6]), int.Parse(item[7]), int.Parse(item[8]), int.Parse(item[9]) }
                        };

                        _equipmentSets[(nextData.set, nextData.count)] = nextData;
                    }
                }
                return _equipmentSets;
            }
        }

        private static Dictionary<int, CostumeData> _costumes = null;
        public static Dictionary<int, CostumeData> Costumes
        {
            get
            {
                if (_costumes == null)
                {
                    _costumes = new();
                    var content = LoadCSV("Bundles/equipment_costume.txt");
                    foreach (var item in content)
                    {
                        _costumes[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            grade = int.Parse(item[1]),
                            slot = int.Parse(item[2]),
                            group = int.Parse(item[3]),
                            optionType = int.Parse(item[4]),
                            unequipCost = int.Parse(item[11]),
                            sellValue = int.Parse(item[12])
                        };
                    }
                }
                return _costumes;
            }
        }

        private static Dictionary<int, DungeonStageData> _dungeonStages = null;
        public static Dictionary<int, DungeonStageData> DungeonStages
        {
            get
            {
                if (_dungeonStages == null)
                {
                    _dungeonStages = new();
                    var content = LoadCSV("Bundles/dungeon_stage.txt");
                    foreach (var item in content)
                    {
                        _dungeonStages[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            chapterId = int.Parse(item[1]),
                            season = int.Parse(item[2]),
                            stageType = int.Parse(item[6]),
                            prevStage = int.Parse(item[9]),
                            nextStage = int.Parse(item[10]),
                            ticketType = int.Parse(item[19]),
                            ticketValue = int.Parse(item[20]),
                            loseGold = int.Parse(item[38]),
                            winGold = int.Parse(item[39]),
                            winMoonstones = int.Parse(item[40]),
                            loseCharacterExp = int.Parse(item[34]),
                            winCharacterExp = int.Parse(item[35]),
                            loseUserExp = int.Parse(item[36]),
                            winUserExp = int.Parse(item[37]),
                            winTickets = int.Parse(item[41]),
                            additionalReward1 = int.Parse(item[42]),
                            additionalReward2 = int.Parse(item[43]),
                            additionalReward3 = int.Parse(item[44]),
                            sRankReward = int.Parse(item[45]),
                            clearMissionId = int.Parse(item[29]),
                            rankMissionId = int.Parse(item[30]),
                            waveId = int.Parse(item[28]),
                            waveReward = int.Parse(item[47])
                        };
                    }
                }
                return _dungeonStages;
            }
        }

        private static Dictionary<int, DungeonChapterData> _dungeonChapters = null;
        public static Dictionary<int, DungeonChapterData> DungeonChapters
        {
            get
            {
                if (_dungeonChapters == null)
                {
                    _dungeonChapters = new();
                    var content = LoadCSV("Bundles/dungeon_chapter.txt");
                    foreach (var item in content)
                    {
                        var starRewards = new Dictionary<int, int>();
                        if (int.Parse(item[11]) != 0)
                            starRewards.Add(int.Parse(item[11]), int.Parse(item[14]));
                        if (int.Parse(item[12]) != 0)
                            starRewards.Add(int.Parse(item[12]), int.Parse(item[15]));
                        if (int.Parse(item[13]) != 0)
                            starRewards.Add(int.Parse(item[13]), int.Parse(item[16]));
                        _dungeonChapters[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            grade = int.Parse(item[2]),
                            type = int.Parse(item[3]),
                            limitId = int.Parse(item[19]),
                            regularSchedule = int.Parse(item[23]),
                            seasonalSchedule = int.Parse(item[24]),
                            starRewards = starRewards,
                            continuePrice = int.Parse(item[20]),
                            continueLimit = int.Parse(item[26])
                        };
                    }
                }
                return _dungeonChapters;
            }
        }

        private static List<DungeonRankMissionData> _dungeonRankMissions = null;
        public static List<DungeonRankMissionData> DungeonRankMissions
        {
            get
            {
                if (_dungeonRankMissions == null)
                {
                    _dungeonRankMissions = new();
                    var content = LoadCSV("Bundles/dungeon_rank_mission.txt");
                    foreach (var item in content)
                    {
                        _dungeonRankMissions.Add(new()
                        {
                            id = int.Parse(item[0]),
                            type = int.Parse(item[1]),
                            turnLimit = int.Parse(item[2]),
                            value1 = int.Parse(item[3]),
                            value2 = int.Parse(item[4])
                        });
                    }
                }
                return _dungeonRankMissions;
            }
        }

        private static List<DungeonClearMissionData> _dungeonClearMissions = null;
        public static List<DungeonClearMissionData> DungeonClearMissions
        {
            get
            {
                if (_dungeonClearMissions == null)
                {
                    _dungeonClearMissions = new();
                    var content = LoadCSV("Bundles/dungeon_clear_mission.txt");
                    foreach (var item in content)
                    {
                        _dungeonClearMissions.Add(new()
                        {
                            id = int.Parse(item[0]),
                            roundNumber = int.Parse(item[1]),
                            clearType = int.Parse(item[3]),
                            defeatType = int.Parse(item[2])
                        });
                    }
                }
                return _dungeonClearMissions;
            }
        }

        private static Dictionary<int, UserLevelData> _userLevels = null;
        public static Dictionary<int, UserLevelData> UserLevels
        {
            get
            {
                if (_userLevels == null)
                {
                    _userLevels = new();
                    var content = LoadCSV("Bundles/user_level.txt");
                    foreach (var item in content)
                    {
                        _userLevels[int.Parse(item[0])] = new()
                        {
                            level = int.Parse(item[0]),
                            maxLevel = int.Parse(item[1]),
                            nextLevelExp = int.Parse(item[2]),
                            maxPveTickets = int.Parse(item[3]),
                            maxPvpTickets = int.Parse(item[4])
                        };
                    }
                }
                return _userLevels;
            }
        }

        private static List<CharacterLevelData> _charLevels = null;
        public static List<CharacterLevelData> CharacterLevels
        {
            get
            {
                if (_charLevels == null)
                {
                    _charLevels = new();
                    var content = LoadCSV("Bundles/char_exp.txt");
                    foreach (var item in content)
                    {
                        _charLevels.Add(new()
                        {
                            grade = int.Parse(item[0]),
                            level = int.Parse(item[1]),
                            nextLevelExp = int.Parse(item[2])
                        });
                    }
                }
                return _charLevels;
            }
        }

        private static List<CharacterGradeData> _charGrades = null;
        public static List<CharacterGradeData> CharacterGrades
        {
            get
            {
                if (_charGrades == null)
                {
                    _charGrades = new();
                    var content = LoadCSV("Bundles/char_grade.txt");
                    foreach (var item in content)
                    {
                        var nextData = new CharacterGradeData()
                        {
                            id = int.Parse(item[0]),
                            sellValue = int.Parse(item[3]),
                            evolutionCost = new(),
                            evolutionGoldCost = int.Parse(item[8]),
                            awakenCost = new(),
                            awakenGoldCost = int.Parse(item[26]),
                            legendAwakenSoulCost = int.Parse(item[27]),
                            enchantExp = new()
                            {
                                { 1, int.Parse(item[11]) },
                                { 2, int.Parse(item[12]) },
                                { 3, int.Parse(item[13]) },
                                { 4, int.Parse(item[14]) },
                                { 5, int.Parse(item[15]) },
                                { 6, int.Parse(item[16]) }
                            },
                            enchantExpRequired = int.Parse(item[10]),
                            enchantGoldCost = int.Parse(item[17]),
                            transcendCost = new() { materialType = int.Parse(item[29]), materialValue = int.Parse(item[30]) },
                            transcendGoldCost = int.Parse(item[31]),
                            legendTranscendSoulCost = int.Parse(item[32]),
                            conversionGoldCost = int.Parse(item[33])
                        };

                        if (int.Parse(item[4]) != 0)
                            nextData.evolutionCost.Add(new() { materialType = int.Parse(item[4]), materialValue = int.Parse(item[5]) });
                        if (int.Parse(item[6]) != 0)
                            nextData.evolutionCost.Add(new() { materialType = int.Parse(item[6]), materialValue = int.Parse(item[7]) });

                        if (int.Parse(item[20]) != 0)
                            nextData.awakenCost.Add(new() { materialType = int.Parse(item[20]), materialValue = int.Parse(item[21]) });
                        if (int.Parse(item[22]) != 0)
                            nextData.awakenCost.Add(new() { materialType = int.Parse(item[22]), materialValue = int.Parse(item[23]) });
                        if (int.Parse(item[24]) != 0)
                            nextData.awakenCost.Add(new() { materialType = int.Parse(item[24]), materialValue = int.Parse(item[25]) });

                        _charGrades.Add(nextData);
                    }
                }
                return _charGrades;
            }
        }

        private static Dictionary<(int, int), GameData> _gameData = null;
        public static Dictionary<(int, int), GameData> GameData
        {
            get
            {
                if (_gameData == null)
                {
                    _gameData = new();
                    var content = LoadCSV("Bundles/game.txt");
                    foreach (var item in content)
                    {
                        _gameData[(int.Parse(item[0]), int.Parse(item[1]))] = new()
                        {
                            tableId = int.Parse(item[0]),
                            dataType = int.Parse(item[1]),
                            value01 = int.Parse(item[2]),
                            value02 = int.Parse(item[3]),
                            value03 = int.Parse(item[4])
                        };
                    }
                }
                return _gameData;
            }
        }

        private static List<SummonData> _summonData = null;
        public static List<SummonData> SummonData
        {
            get
            {
                if (_summonData == null)
                {
                    _summonData = new();
                    var content = LoadCSV("Bundles/summon.txt");
                    foreach (var item in content)
                    {
                        _summonData.Add(new()
                        {
                            id = int.Parse(item[0]),
                            type = int.Parse(item[1]),
                            rewardList = int.Parse(item[2]),
                            weight = int.Parse(item[3]),
                            tutorialFlag = int.Parse(item[7]),
                            order = int.Parse(item[8]),
                            tokenType = int.Parse(item[9]),
                            tokenPrice = int.Parse(item[10]),
                            goldPrice = int.Parse(item[11]),
                            repeatCount = int.Parse(item[12]),
                            gainPoints = int.Parse(item[24])
                        });
                    }
                }
                return _summonData;
            }
        }

        private static Dictionary<int, LoginRewardData> _loginRewards = null;
        public static Dictionary<int, LoginRewardData> LoginRewards
        {
            get
            {
                if (_loginRewards == null)
                {
                    _loginRewards = new();
                    var content = LoadCSV("Bundles/login_reward.txt");
                    foreach (var item in content)
                    {
                        _loginRewards[int.Parse(item[0])] = new()
                        {
                            day = int.Parse(item[0]),
                            reward = int.Parse(item[1]),
                            expire = int.Parse(item[3]),
                            desc = item[4]
                        };
                    }
                }
                return _loginRewards;
            }
        }

        private static List<CollectionRewardData> _collectionRewards = null;
        public static List<CollectionRewardData> CollectionRewards
        {
            get
            {
                if (_collectionRewards == null)
                {
                    _collectionRewards = new();
                    var content = LoadCSV("Bundles/collection.txt");
                    foreach (var item in content)
                    {
                        _collectionRewards.Add(new()
                        {
                            id = int.Parse(item[0]),
                            charGroups = new()
                            {
                                int.Parse(item[2]),
                                int.Parse(item[3]),
                                int.Parse(item[4]),
                                int.Parse(item[5])
                            },
                            reward = int.Parse(item[7])
                        });
                    }
                }
                return _collectionRewards;
            }
        }

        private static Dictionary<(int, int), SkillData> _skillData = null;
        public static Dictionary<(int, int), SkillData> SkillData
        {
            get
            {
                if (_skillData == null)
                {
                    _skillData = new();
                    var content = LoadCSV("Bundles/char_skill.txt");
                    foreach (var item in content)
                    {
                        _skillData[(int.Parse(item[0]), int.Parse(item[2]))] = new()
                        {
                            id = int.Parse(item[0]),
                            currentLevel = int.Parse(item[2]),
                            maxLevel = int.Parse(item[3]),
                            isLegend = int.Parse(item[6]) != 0,
                            requiredGrade = int.Parse(item[1])
                        };
                    }
                }
                return _skillData;
            }
        }

        private static Dictionary<int, ItemCraftData> _craftData = null;
        public static Dictionary<int, ItemCraftData> ItemCrafts
        {
            get
            {
                if (_craftData == null)
                {
                    _craftData = new();
                    var content = LoadCSV("Bundles/manufacturing.txt");
                    foreach (var item in content)
                    {
                        _craftData[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            baseMaterial = new()
                            {
                                materialType = int.Parse(item[1]),
                                materialId = int.Parse(item[2]),
                                materialValue = int.Parse(item[3])
                            },
                            additionalMaterial = new()
                            {
                                materialType = int.Parse(item[4]),
                                materialId = int.Parse(item[5]),
                                materialValue = int.Parse(item[6])
                            },
                            goldCost = int.Parse(item[7]),
                            rewardId = int.Parse(item[8]),
                            craftType = (ItemCraftType) int.Parse(item[9])
                        };
                    }
                }
                return _craftData;
            }
        }

        private static Dictionary<(int, int), RelicData> _relicData = null;
        public static Dictionary<(int, int), RelicData> Relics
        {
            get
            {
                if (_relicData == null)
                {
                    _relicData = new();
                    var content = LoadCSV("Bundles/equipment_relic.txt");
                    foreach (var item in content)
                    {
                        _relicData[(int.Parse(item[0]), int.Parse(item[1]))] = new()
                        {
                            id = int.Parse(item[0]),
                            level = int.Parse(item[1]),
                            coreMaterial = new()
                            {
                                materialType = int.Parse(item[2]),
                                materialValue = int.Parse(item[3])
                            },
                            additionalMaterial = new()
                            {
                                materialType = int.Parse(item[4]),
                                materialValue = int.Parse(item[5])
                            }
                        };
                    }
                }
                return _relicData;
            }
        }

        private static List<SeasonalScheduleData> _seasonalSchedules = null;
        public static List<SeasonalScheduleData> SeasonalSchedules
        {
            get
            {
                if (_seasonalSchedules == null)
                {
                    _seasonalSchedules = new();
                    var content = LoadCSV("Bundles/seasonal_schedule.txt");
                    foreach (var item in content)
                    {
                        _seasonalSchedules.Add(new()
                        {
                            id = int.Parse(item[0]),
                            season = int.Parse(item[1]),
                            type = int.Parse(item[2]),
                            startDay = (DayOfWeek)int.Parse(item[4]),
                        });
                    }
                }
                return _seasonalSchedules;
            }
        }

        private static List<DungeonLimitData> _dungeonLimits = null;
        public static List<DungeonLimitData> DungeonLimits
        {
            get
            {
                if (_dungeonLimits == null)
                {
                    _dungeonLimits = new();
                    var content = LoadCSV("Bundles/dungeon_limit.txt");
                    foreach (var item in content)
                    {
                        _dungeonLimits.Add(new()
                        {
                            id = int.Parse(item[0]),
                            entries = int.Parse(item[1]),
                            purchaseLimit = int.Parse(item[2]),
                            purchaseCount = int.Parse(item[3]),
                            price = new()
                            {
                                materialType = int.Parse(item[4]),
                                materialValue = int.Parse(item[5])
                            }
                        });
                    }
                }
                return _dungeonLimits;
            }
        }

        private static Dictionary<(int, int), WaveRewardData> _waveRewards = null;
        public static Dictionary<(int, int), WaveRewardData> WaveRewards
        {
            get
            {
                if (_waveRewards == null)
                {
                    _waveRewards = new();
                    var content = LoadCSV("Bundles/wave_reward.txt");
                    foreach (var item in content)
                    {
                        _waveRewards[(int.Parse(item[0]), int.Parse(item[1]))] = new()
                        {
                            day = int.Parse(item[0]),
                            waves = int.Parse(item[1]),
                            firstReward = int.Parse(item[2]),
                            secondReward = int.Parse(item[3])
                        };
                    }
                }
                return _waveRewards;
            }
        }

        private static Dictionary<(int, int), DailyDungeonRewardData> _dailyDungeonRewards = null;
        public static Dictionary<(int, int), DailyDungeonRewardData> DailyDungeonRewards
        {
            get
            {
                if (_dailyDungeonRewards == null)
                {
                    _dailyDungeonRewards = new();
                    var content = LoadCSV("Bundles/daydungeon_daily_reward.txt");
                    foreach (var item in content)
                    {
                        _dailyDungeonRewards[(int.Parse(item[0]), int.Parse(item[1]))] = new()
                        {
                            day = int.Parse(item[0]),
                            wins = int.Parse(item[1]),
                            firstReward = int.Parse(item[2]),
                            secondReward = int.Parse(item[3])
                        };
                    }
                }
                return _dailyDungeonRewards;
            }
        }

        private static List<CronusStageData> _cronusStages = null;
        public static List<CronusStageData> CronusStages
        {
            get
            {
                if (_cronusStages == null)
                {
                    _cronusStages = new();
                    var content = LoadCSV("Bundles/cronustower.txt");
                    foreach (var item in content)
                    {
                        var next = new CronusStageData()
                        {
                            id = int.Parse(item[0]),
                            season = int.Parse(item[1]),
                            grade = int.Parse(item[2]),
                            hidden = int.Parse(item[3]) != 0,
                            floor = int.Parse(item[4]),
                            firstClearReward = int.Parse(item[5]),
                            hiddenStages = new()
                            {
                                int.Parse(item[6]),
                                int.Parse(item[7])
                            },
                            missions = new()
                        };

                        foreach (var hiddenStage in next.hiddenStages)
                        {
                            if (hiddenStage != 0)
                                next.missions.Add(DungeonStages[hiddenStage].rankMissionId);
                        }

                        _cronusStages.Add(next);
                    }
                }
                return _cronusStages;
            }
        }

        private static Dictionary<int, MagicShopUnlockData> _magicShopUnlocks = null;
        public static Dictionary<int, MagicShopUnlockData> MagicShopUnlocks
        {
            get
            {
                if (_magicShopUnlocks == null)
                {
                    _magicShopUnlocks = new();
                    var content = LoadCSV("Bundles/magic_shop_unlockprice.txt");
                    foreach (var item in content)
                    {
                        _magicShopUnlocks[int.Parse(item[0])] = new()
                        {
                            slot = int.Parse(item[0]),
                            goodsType = int.Parse(item[1]),
                            cost = int.Parse(item[2])
                        };
                    }
                }
                return _magicShopUnlocks;
            }
        }

        private static Dictionary<int, ShopData> _shopData = null;
        public static Dictionary<int, ShopData> ShopDetails
        {
            get
            {
                if (_shopData == null)
                {
                    _shopData = new();
                    var content = LoadCSV("Bundles/shop.txt");
                    foreach (var item in content)
                    {
                        _shopData[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            type = int.Parse(item[1]),
                            package = int.Parse(item[5]),
                            priceType = int.Parse(item[15]),
                            priceValue = double.Parse(item[16]),
                            purchaseLimit = ShopData.LimitFromNumber(int.Parse(item[17])),
                            purchaseCount = int.Parse(item[18]),
                            sendMail = int.Parse(item[19]) != 0
                        };
                    }
                }
                return _shopData;
            }
        }

        private static Dictionary<int, BoostItemData> _boostData = null;
        public static Dictionary<int, BoostItemData> BoostData
        {
            get
            {
                if (_boostData == null)
                {
                    _boostData = new();
                    var content = LoadCSV("Bundles/item_boost.txt");
                    foreach (var item in content)
                    {
                        _boostData[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            type = int.Parse(item[1]),
                            duration = int.Parse(item[3])
                        };
                    }
                }
                return _boostData;
            }
        }

        private static Dictionary<int, ItemData> _itemData = null;
        public static Dictionary<int, ItemData> ItemDetails
        {
            get
            {
                if (_itemData == null)
                {
                    _itemData = new();
                    var content = LoadCSV("Bundles/item.txt");
                    foreach (var item in content)
                    {
                        _itemData[int.Parse(item[0])] = new()
                        {
                            id = int.Parse(item[0]),
                            type = Enum.Parse<ItemType>(item[1]),
                            package = int.Parse(item[7]),
                        };
                    }
                }
                return _itemData;
            }
        }

        private static List<PvPGradeData> _pvpGrades = null;
        public static List<PvPGradeData> PvPGrades
        {
            get
            {
                if (_pvpGrades == null)
                {
                    _pvpGrades = new();
                    var content = LoadCSV("Bundles/pvp_grade.txt");
                    foreach (var item in content)
                    {
                        _pvpGrades.Add(new()
                        {
                            id = (PVP_GRADE_TYPE)int.Parse(item[0]),
                            grade = int.Parse(item[1]),
                            resetScore = int.Parse(item[2]),
                            minScore = int.Parse(item[3]),
                            maxScore = int.Parse(item[4]),
                            honorPoint = int.Parse(item[5]),
                            losePoint = int.Parse(item[9])
                        });
                    }
                }
                return _pvpGrades;
            }
        }

        private static List<PvPDailyRewardData> _pvpDailies = null;
        public static List<PvPDailyRewardData> PvPDailyRewards
        {
            get
            {
                if (_pvpDailies == null)
                {
                    _pvpDailies = new();
                    var content = LoadCSV("Bundles/pvp_daily_reward.txt");
                    foreach (var item in content)
                    {
                        _pvpDailies.Add(new()
                        {
                            grade = int.Parse(item[0]),
                            count = int.Parse(item[1]),
                            firstReward = int.Parse(item[2]),
                            secondReward = int.Parse(item[3])
                        });
                    }
                }
                return _pvpDailies;
            }
        }

        private static List<ObjectBuffData> _objectBuffs = null;
        public static List<ObjectBuffData> ObjectBuffs
        {
            get
            {
                if (_objectBuffs == null)
                {
                    _objectBuffs = new();
                    var content = LoadCSV("Bundles/object_buff.txt");
                    foreach (var item in content)
                    {
                        _objectBuffs.Add(new()
                        {
                            id = int.Parse(item[0]),
                            level = int.Parse(item[2]),
                            maxLevel = int.Parse(item[3]),
                            price = int.Parse(item[4])
                        });
                    }
                }
                return _objectBuffs;
            }
        }

        private static List<NexusLevelData> _nexusLevels = null;
        public static List<NexusLevelData> NexusLevels
        {
            get
            {
                if (_nexusLevels == null)
                {
                    _nexusLevels = new();
                    var content = LoadCSV("Bundles/nexus_level.txt");
                    foreach (var item in content)
                    {
                        _nexusLevels.Add(new()
                        {
                            nexusID = int.Parse(item[0]),
                            minLevel = int.Parse(item[1]),
                            maxLevel = int.Parse(item[2]),
                            evolvePrice = int.Parse(item[3]),
                            currentLevel = int.Parse(item[4]),
                            statType = int.Parse(item[5]),
                            levelPrice = int.Parse(item[6])
                        });
                    }
                }
                return _nexusLevels;
            }
        }

        private static Dictionary<int, SRankRewardData> _rankRewards = null;
        public static Dictionary<int, SRankRewardData> SRankRewards
        {
            get
            {
                if (_rankRewards == null)
                {
                    _rankRewards = new();
                    var content = LoadCSV("Bundles/scenario_sclass_reward.txt");
                    foreach (var item in content)
                    {
                        _rankRewards[int.Parse(item[0])] = new()
                        {
                            difficulty = int.Parse(item[0]),
                            count = int.Parse(item[2]),
                            rewardID = int.Parse(item[3])
                        };
                    }
                }
                return _rankRewards;
            }
        }

        private static List<UltimateTranscendenceData> _ultimateTranscendance = null;
        public static List<UltimateTranscendenceData> UltimateTranscendence
        {
            get
            {
                if (_ultimateTranscendance == null)
                {
                    _ultimateTranscendance = new();
                    var content = LoadCSV("Bundles/ultimate_transcendence.txt");
                    foreach (var item in content)
                    {
                        var result = new UltimateTranscendenceData()
                        {
                            transLevel = int.Parse(item[0]),
                            mainMaterial = new()
                            {
                                materialType = int.Parse(item[2]),
                                materialValue = int.Parse(item[3])
                            },
                            directionMaterial = new(),
                            goldCost = int.Parse(item[6]),
                            minLevel = int.Parse(item[7]),
                            maxLevel = int.Parse(item[8])
                        };

                        var directions = item[1].Split(";");
                        var materials = item[4].Split(";");

                        for(var index = 0; index < directions.Length; index++)
                        {
                            result.directionMaterial[int.Parse(directions[index])] = new()
                            {
                                materialType = int.Parse(materials[index]),
                                materialValue = int.Parse(item[5])
                            };
                        }

                        _ultimateTranscendance.Add(result);
                    }
                }
                return _ultimateTranscendance;
            }
        }

        private static List<EventQuestData> _eventQuests = null;
        public static List<EventQuestData> EventQuests
        {
            get
            {
                if (_eventQuests == null)
                {
                    _eventQuests = new();
                    var content = LoadCSV("Bundles/events_quests.txt");
                    foreach (var item in content)
                    {
                        _eventQuests.Add(new()
                        {
                            eventID = int.Parse(item[0]),
                            questID = int.Parse(item[1]),
                            conditionMode = int.Parse(item[2]),
                            conditionType = int.Parse(item[3]),
                            requirement = int.Parse(item[4]),
                            pointID = int.Parse(item[5]),
                            pointsPerProgress = int.Parse(item[6])
                        });
                    }
                }
                return _eventQuests;
            }
        }

        private static List<EventSectionData> _eventSections = null;
        public static List<EventSectionData> EventSections
        {
            get
            {
                if (_eventSections == null)
                {
                    _eventSections = new();
                    var content = LoadCSV("Bundles/events_sections.txt");
                    foreach (var item in content)
                    {
                        _eventSections.Add(new()
                        {
                            eventID = int.Parse(item[0]),
                            sectionType = (EventSectionType) int.Parse(item[1]),
                            sectionParameters = item[2].Split(";").Select(x => {
                                if (int.TryParse(x, out var i)) return i;
                                return 0;
                            }).ToList(),
                            lockTrackingID = int.Parse(item[3]),
                            lockTrackingKey = item[4],
                            lockTrackingValue = item[5]
                        });
                    }
                }
                return _eventSections;
            }
        }

        private static List<EventClaimData> _eventClaims = null;
        public static List<EventClaimData> EventClaims
        {
            get
            {
                if (_eventClaims == null)
                {
                    _eventClaims = new();
                    var content = LoadCSV("Bundles/event_rewards.txt");
                    foreach (var item in content)
                    {
                        var questList = item[3].Split(";").Select(x => int.Parse(x)).ToList();
                        _eventClaims.Add(new()
                        {
                            eventID = int.Parse(item[0]),
                            claimID = int.Parse(item[1]),
                            claimType = (EventClaimType)int.Parse(item[2]),
                            extraData = questList,
                            pointID = int.Parse(item[4]),
                            rewardPoints = int.Parse(item[5]),
                            rewardPackage = int.Parse(item[6]),
                            claimLimit = int.Parse(item[7])
                        });
                    }
                }
                return _eventClaims;
            }
        }

        private static Dictionary<int, EventListData> _eventList = null;
        public static Dictionary<int, EventListData> EventList
        {
            get
            {
                if (_eventList == null)
                {
                    _eventList = new();
                    var content = LoadCSV("Bundles/events_list.txt");
                    foreach (var item in content)
                    {
                        var eventID = int.Parse(item[0]);
                        _eventList[eventID] = new()
                        {
                            eventID = eventID,
                            start = long.Parse(item[1]),
                            end = long.Parse(item[2])
                        };
                    }
                }
                return _eventList;
            }
        }

        private static List<WorldBossData> _worldBoss = null;
        public static List<WorldBossData> WorldBoss
        {
            get
            {
                if (_worldBoss == null)
                {
                    _worldBoss = new();
                    var content = LoadCSV("Bundles/worldboss.txt");
                    foreach (var item in content)
                    {
                        _worldBoss.Add(new()
                        {
                            day = int.Parse(item[1]),
                            bossID = int.Parse(item[4])
                        });
                    }
                }
                return _worldBoss;
            }
        }

        private static List<WorldBossAttackData> _worldBossAttack = null;
        public static List<WorldBossAttackData> WorldBossAttack
        {
            get
            {
                if (_worldBossAttack == null)
                {
                    _worldBossAttack = new();
                    var content = LoadCSV("Bundles/worldboss_attack.txt");
                    foreach (var item in content)
                    {
                        _worldBossAttack.Add(new()
                        {
                            attackBossID = int.Parse(item[0]),
                            difficulty = int.Parse(item[1]),
                            mainBossID = int.Parse(item[2]),
                            joinReward = int.Parse(item[10]),
                            clearReward = new() {
                                int.Parse(item[11]),
                                int.Parse(item[12]),
                                int.Parse(item[13]),
                            },
                            killReward = int.Parse(item[18])
                        });
                    }
                }
                return _worldBossAttack;
            }
        }

        private static List<WorldBossGradeData> _worldBossGrades = null;
        public static List<WorldBossGradeData> WorldBossGrades
        {
            get
            {
                if (_worldBossGrades == null)
                {
                    _worldBossGrades = new();
                    var content = LoadCSV("Bundles/worldboss_grade.txt");
                    foreach (var item in content)
                    {
                        _worldBossGrades.Add(new()
                        {
                            grade = int.Parse(item[0]),
                            score = int.Parse(item[2]),
                            seasonScore = int.Parse(item[3]),
                            participationReward = int.Parse(item[4]),
                            bossReward = int.Parse(item[5]),
                            seasonReward = int.Parse(item[6])
                        });
                    }
                }
                return _worldBossGrades;
            }
        }

        private static List<WorldBossRankData> _worldBossRanks = null;
        public static List<WorldBossRankData> WorldBossRanks
        {
            get
            {
                if (_worldBossRanks == null)
                {
                    _worldBossRanks = new();
                    var content = LoadCSV("Bundles/worldboss_rank.txt");
                    foreach (var item in content)
                    {
                        _worldBossRanks.Add(new()
                        {
                            grade = int.Parse(item[0]),
                            minRank = int.Parse(item[1]),
                            maxRank = int.Parse(item[2]),
                            bossReward = new() { int.Parse(item[5]), int.Parse(item[7]) },
                            seasonReward = new() { int.Parse(item[6]), int.Parse(item[8]) },
                        });
                    }
                }
                return _worldBossRanks;
            }
        }

        private static List<PvPRewardData> _pvpRewards = null;
        public static List<PvPRewardData> PvPRewards
        {
            get
            {
                if (_pvpRewards == null)
                {
                    _pvpRewards = new();
                    var content = LoadCSV("Bundles/pvp_reward.txt");
                    foreach (var item in content)
                    {
                        _pvpRewards.Add(new()
                        {
                            type = (PVP_GRADE_TYPE)int.Parse(item[0]),
                            grade = int.Parse(item[1]),
                            minRank = int.Parse(item[2]),
                            maxRank = int.Parse(item[3]),
                            rewards = new() { int.Parse(item[4]), int.Parse(item[5]) }
                        });
                    }
                }
                return _pvpRewards;
            }
        }

        private static List<List<string>> LoadCSV(string filename)
        {
            var result = new List<List<string>>();

            var content = File.ReadAllLines(filename);
            foreach(var line in content)
            {
                result.Add([.. line.Split(',')]);
            }

            return result;
        }
    }
}