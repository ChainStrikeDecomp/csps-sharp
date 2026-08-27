using CSPS.Data.CSV;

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
                            name = item[1]
                        };
                    }
                }
                return _goods;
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
                            transcendance = int.Parse(item[5]),
                            awakened = int.Parse(item[6]),
                            maxLevel = int.Parse(item[8]),
                            leaderSkillId = int.Parse(item[17]),
                            upgradeId = int.Parse(item[27]),
                            groupId = int.Parse(item[28])
                        };
                    }
                }
                return _characters;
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

        public static int GetDungeonLimitCount(int limitID)
        {
            return 0;
            // TODO: load this from dungeon limit CSV!
        }
    }
}