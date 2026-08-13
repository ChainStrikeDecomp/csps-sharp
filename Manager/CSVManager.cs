using CSPS.Data.CSV;
using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class CSVManager
    {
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