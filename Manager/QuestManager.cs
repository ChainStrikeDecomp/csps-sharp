using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Shared;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class QuestManager
    {
        public static List<TutorialInfo> GetCompletedTutorialsByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<TutorialInfo>($"SELECT * FROM tutorials WHERE user_id = {provider.Parameter}", userID);
        }

        public static void CompleteTutorial(long userID, int tutorialID, int orderID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"INSERT INTO tutorials (user_id, tutorial_id, order_id) VALUES ({provider.Parameter}, {provider.Parameter}, {provider.Parameter})", userID, tutorialID, orderID);
        }

        public static List<QuestInfo> GetQuestProgressByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<QuestInfo>($"SELECT * FROM quests WHERE user_id = {provider.Parameter}", userID);
        }

        public static QuestInfo? GetQuestProgress(long userID, int questID, AbstractDataProvider provider)
        {
            var results = provider.ExecuteQuery<QuestInfo>($"SELECT * FROM quests WHERE user_id = {provider.Parameter} AND id = {provider.Parameter}", userID, questID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static DailyQuestCompletionInfo? GetDailyQuestProgress(long userID, int questID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            var results = provider.ExecuteQuery<DailyQuestCompletionInfo>($"SELECT * FROM daily_quest_completion WHERE user_id = {provider.Parameter} AND quest_id = {provider.Parameter} AND insert_time >= {provider.Parameter}", userID, questID, timestamp);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static List<QuestData> GetDailyQuests(int questID = 0, int conditionMode = 0, int conditionType = 0)
        {
            var allQuests = CSVManager.DailyQuests.AsEnumerable();

            // filter
            if (questID != 0) allQuests = allQuests.Where(x => x.id == questID);
            if (conditionMode != 0) allQuests = allQuests.Where(x => x.conditionMode == conditionMode);
            if (conditionType != 0) allQuests = allQuests.Where(x => x.conditionType == conditionType);

            return allQuests.ToList();
        }

        public static List<QuestProgressObj>? SetDailyQuestProgressWithType(long userID, int progress, AbstractDataProvider provider, int questID = 0, int conditionMode = 0, int conditionType = 0)
        {
            if (questID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested quest update would target all quests!!");
            }
            return SetDailyQuestProgress(userID, GetDailyQuests(questID, conditionMode, conditionType), progress, provider);
        }

        public static List<QuestProgressObj>? SetDailyQuestProgress(long userID, List<QuestData> quests, int progress, AbstractDataProvider provider)
        {
            if (quests.Count == 0) return null;

            foreach (var quest in quests)
            {
                SetDailyQuestProgress(userID, quest, progress, provider);
            }
            return QuestProgressObj.FromQuestInfo(GetQuestProgressByUserID(userID, provider).Where(x => quests.Any(y => y.id == x.ID)).ToList());
        }

        public static void SetDailyQuestProgress(long userID, QuestData quest, int progress, AbstractDataProvider provider)
        {
            if (GetDailyQuestProgress(userID, quest.id, provider) == null)
            {
                provider.Insert("daily_quest_completion", new DailyQuestCompletionInfo()
                {
                    UserID = userID,
                    QuestID = quest.id,
                    Progress = Math.Min(progress, quest.conditionValue),
                    IsCleared = false,
                    InsertTime = CSPSUtil.GetTimestamp()
                }, new string[] { "id" });
            }
            else
            {
                provider.ExecuteQueryNoResult($"UPDATE daily_quest_completion SET progress = {provider.Parameter} WHERE user_id = {provider.Parameter} AND quest_id = {provider.Parameter}", progress, userID, quest.id);
            }
        }

        public static List<QuestProgressObj>? AddDailyQuestProgressWithType(long userID, int progress, AbstractDataProvider provider, int questID = 0, int conditionMode = 0, int conditionType = 0)
        {
            if (questID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested quest update would target all quests!!");
            }
            return AddDailyQuestProgress(userID, GetDailyQuests(questID, conditionMode, conditionType), progress, provider);
        }

        public static List<QuestProgressObj>? AddDailyQuestProgress(long userID, List<QuestData> quests, int progress, AbstractDataProvider provider)
        {
            if (quests.Count == 0) return null;

            foreach (var quest in quests)
            {
                AddDailyQuestProgress(userID, quest, progress, provider);
            }
            return QuestProgressObj.FromQuestInfo(GetQuestProgressByUserID(userID, provider).Where(x => quests.Any(y => y.id == x.ID)).ToList());
        }

        public static void AddDailyQuestProgress(long userID, QuestData quest, int progress, AbstractDataProvider provider)
        {
            if (GetDailyQuestProgress(userID, quest.id, provider) == null)
            {
                provider.Insert("daily_quest_completion", new DailyQuestCompletionInfo()
                {
                    UserID = userID,
                    QuestID = quest.id,
                    Progress = Math.Min(progress, quest.conditionValue),
                    IsCleared = false,
                    InsertTime = CSPSUtil.GetTimestamp()
                }, new string[] { "id" });
            }
            else
            {
                provider.ExecuteQueryNoResult($"UPDATE daily_quest_completion SET progress = progress + {provider.Parameter} WHERE user_id = {provider.Parameter} AND quest_id = {provider.Parameter}", progress, userID, quest.id);
            }
        }

        public static List<QuestData> GetQuests(int questID = 0, int conditionMode = 0, int conditionType = 0, int questType = 0)
        {
            if (questType == QuestConstants.QUEST_TYPE_DAILY) return GetDailyQuests(questID, conditionMode, conditionType);

            var allQuests = CSVManager.MainQuests.Concat(CSVManager.TrainingQuests).Concat(CSVManager.AchievementQuests).AsEnumerable();

            // filter
            if (questID != 0) allQuests = allQuests.Where(x => x.id == questID);
            if (conditionMode != 0) allQuests = allQuests.Where(x => x.conditionMode == conditionMode);
            if (conditionType != 0) allQuests = allQuests.Where(x => x.conditionType == conditionType);
            if (questType != 0) allQuests = allQuests.Where(x => x.type == questType);

            return allQuests.ToList();
        }

        public static List<QuestProgressObj>? SetQuestProgressWithType(long userID, int progress, AbstractDataProvider provider, int questID = 0, int conditionMode = 0, int conditionType = 0)
        {
            if (questID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested quest update would target all quests!!");
            }
            return SetQuestProgress(userID, GetQuests(questID, conditionMode, conditionType), progress, provider);
        }

        public static List<QuestProgressObj>? SetQuestProgress(long userID, List<QuestData> quests, int progress, AbstractDataProvider provider)
        {
            if (quests.Count == 0) return null;

            foreach (var quest in quests)
            {
                SetQuestProgress(userID, quest, progress, provider);
            }
            return QuestProgressObj.FromQuestInfo(GetQuestProgressByUserID(userID, provider).Where(x => quests.Any(y => y.id == x.ID)).ToList());
        }

        public static void SetQuestProgress(long userID, QuestData quest, int progress, AbstractDataProvider provider)
        {
            if (GetQuestProgress(userID, quest.id, provider) == null)
            {
                provider.Insert("quests", new QuestInfo()
                {
                    UserID = userID,
                    ID = quest.id,
                    Type = quest.type,
                    Progress = Math.Min(progress, quest.conditionValue),
                    ReceivedReward = false,
                    InsertTime = CSPSUtil.GetTimestamp()
                });
            }
            else
            {
                provider.ExecuteQueryNoResult($"UPDATE quests SET progress = {provider.Parameter} WHERE user_id = {provider.Parameter} AND id = {provider.Parameter} AND type = {provider.Parameter}", progress, userID, quest.id, quest.type);
            }
        }

        public static List<QuestProgressObj>? AddQuestProgressWithType(long userID, int progress, AbstractDataProvider provider, int questID = 0, int conditionMode = 0, int conditionType = 0)
        {
            if (questID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested quest update would target all quests!!");
            }
            return AddQuestProgress(userID, GetQuests(questID, conditionMode, conditionType), progress, provider);
        }

        public static List<QuestProgressObj>? AddQuestProgress(long userID, List<QuestData> quests, int progress, AbstractDataProvider provider)
        {
            if (quests.Count == 0) return null;

            var unlockedQuests = new List<int>();
            foreach (var quest in quests)
            {
                AddQuestProgress(userID, quest, progress, provider);
                if (quest.type == QuestConstants.QUEST_TYPE_MAIN)
                {
                    unlockedQuests.AddRange(CSVManager.MainQuests.Where(x => x.prev == quest.id).Select(x => x.id));
                }
            }
            return QuestProgressObj.FromQuestInfo(GetQuestProgressByUserID(userID, provider).Where(x => quests.Any(y => y.id == x.ID) || unlockedQuests.Any(y => y == x.ID)).ToList());
        }

        public static void AddQuestProgress(long userID, QuestData quest, int progress, AbstractDataProvider provider, bool unlock = true)
        {
            if (GetQuestProgress(userID, quest.id, provider) == null)
            {
                provider.Insert("quests", new QuestInfo()
                {
                    UserID = userID,
                    ID = quest.id,
                    Type = quest.type,
                    Progress = Math.Min(progress, quest.conditionValue),
                    ReceivedReward = false,
                    InsertTime = CSPSUtil.GetTimestamp()
                });
            }
            else
            {
                provider.ExecuteQueryNoResult($"UPDATE quests SET progress = progress + {provider.Parameter} WHERE user_id = {provider.Parameter} AND id = {provider.Parameter} AND type = {provider.Parameter}", progress, userID, quest.id, quest.type);
            }

            // unlock subsequent main quests
            if (quest.type == QuestConstants.QUEST_TYPE_MAIN && unlock)
            {
                foreach(var nextQuest in CSVManager.MainQuests.Where(x => x.prev == quest.id))
                {
                    AddQuestProgress(userID, nextQuest, 0, provider, unlock: false);
                }
            }
        }

        public static void CompleteQuest(long userID, int questID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE quests SET received_reward = true WHERE user_id = {provider.Parameter} AND id = {provider.Parameter}", userID, questID);
        }

        public static List<DailyQuestCompletionInfo> GetAllDailyQuestProgress(long userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            var missions = provider.ExecuteQuery<DailyQuestCompletionInfo>($"SELECT * FROM daily_quest_completion WHERE user_id = {provider.Parameter} AND insert_time >= {provider.Parameter}", userID, timestamp);
            return missions;
        }

        public static List<QuestProgressObj> GetAllDailyQuests(long userID, AbstractDataProvider provider)
        {
            var dailyProgress = GetAllDailyQuestProgress(userID, provider);
            var dailyQuests = QuestProgressObj.FromQuestInfo(dailyProgress);
            foreach (var quest in CSVManager.DailyQuests)
            {
                if (!dailyQuests.Any(x => x.ID == quest.id))
                {
                    dailyQuests.Add(new()
                    {
                        ID = quest.id,
                        ConditionValue = 0,
                        RewardId = 0,
                        InsertTime = CSPSUtil.GetMidnightTimestamp()
                    });
                }
            }
            return dailyQuests;
        }

        public static void CompleteDailyQuest(long userID, int questID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            provider.ExecuteQueryNoResult($"UPDATE daily_quest_completion SET is_cleared = true WHERE user_id = {provider.Parameter} AND quest_id = {provider.Parameter} AND insert_time >= {provider.Parameter}", userID, questID, timestamp);
        }
    }
}