using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Shared;
using GenHTTP.Api.Protocol;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace CSPS.Manager
{
    public class QuestManager
    {
        public static async Task<List<TutorialInfo>> GetCompletedTutorialsByUserID(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<TutorialInfo>($"SELECT * FROM tutorials WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task CompleteTutorial(long userID, int tutorialID, int orderID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"INSERT INTO tutorials (user_id, tutorial_id, order_id) VALUES ({provider.Parameter}, {provider.Parameter}, {provider.Parameter})", userID, tutorialID, orderID);
        }

        public static async Task<List<QuestInfo>> GetQuestProgressByUserID(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<QuestInfo>($"SELECT * FROM quests WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task<QuestInfo?> GetQuestProgress(long userID, int questID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<QuestInfo>($"SELECT * FROM quests WHERE user_id = {provider.Parameter} AND id = {provider.Parameter}", userID, questID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task<DailyQuestCompletionInfo?> GetDailyQuestProgress(long userID, int questID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            var results = await provider.ExecuteQuery<DailyQuestCompletionInfo>($"SELECT * FROM daily_quest_completion WHERE user_id = {provider.Parameter} AND quest_id = {provider.Parameter} AND insert_time >= {provider.Parameter}", userID, questID, timestamp);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static List<QuestData> GetDailyQuests(int questID = 0, int conditionMode = 0, int conditionType = 0, bool includeEmptyType = false)
        {
            var allQuests = CSVManager.DailyQuests.AsEnumerable();

            // filter
            if (questID != 0) allQuests = allQuests.Where(x => x.id == questID);
            if (conditionMode != 0) allQuests = allQuests.Where(x => x.conditionMode == conditionMode);
            if (conditionType != 0) allQuests = allQuests.Where(x => x.conditionType == conditionType || (x.conditionType == 0 && includeEmptyType));

            return allQuests.ToList();
        }

        public static async Task SetDailyQuestProgressWithType(long userID, int progress, AbstractDataProvider provider, int questID = 0, int conditionMode = 0, int conditionType = 0, bool includeEmptyType = false)
        {
            if (questID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested quest update would target all quests!!");
            }
            await SetDailyQuestProgress(userID, GetDailyQuests(questID, conditionMode, conditionType, includeEmptyType), progress, provider);
        }

        public static async Task SetDailyQuestProgress(long userID, List<QuestData> quests, int progress, AbstractDataProvider provider)
        {
            foreach (var quest in quests)
            {
                if (await quest.IsOpen(userID, provider))
                    await SetDailyQuestProgress(userID, quest, progress, provider);
                else
                    Console.WriteLine($"Quests :: Skipping update for quest with ID {quest.id} because unlock condition is not met: {quest.unlockType}, {quest.unlockRequirement}");
            }
        }

        public static async Task SetDailyQuestProgress(long userID, QuestData quest, int progress, AbstractDataProvider provider)
        {
            try
            {
                if (await GetDailyQuestProgress(userID, quest.id, provider) == null)
                {
                    await provider.Insert("daily_quest_completion", new DailyQuestCompletionInfo()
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
                    await provider.ExecuteQueryNoResult($"UPDATE daily_quest_completion SET progress = {provider.Parameter} WHERE user_id = {provider.Parameter} AND quest_id = {provider.Parameter}", progress, userID, quest.id);
                }

                provider.dailyDataChanges.Add(quest.id);
            } 
            catch (Exception ex)
            {
                Console.WriteLine($"Error in daily quest set: {ex.Message}");
            }
        }

        public static async Task AddDailyQuestProgressWithType(long userID, int progress, AbstractDataProvider provider, int questID = 0, int conditionMode = 0, int conditionType = 0, bool includeEmptyType = false)
        {
            if (questID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested quest update would target all quests!!");
            }
            await AddDailyQuestProgress(userID, GetDailyQuests(questID, conditionMode, conditionType, includeEmptyType), progress, provider);
        }

        public static async Task AddDailyQuestProgress(long userID, List<QuestData> quests, int progress, AbstractDataProvider provider)
        {
            foreach (var quest in quests)
            {
                if (await quest.IsOpen(userID, provider))
                    await AddDailyQuestProgress(userID, quest, progress, provider);
                else
                    Console.WriteLine($"Quests :: Skipping update for quest with ID {quest.id} because unlock condition is not met: {quest.unlockType}, {quest.unlockRequirement}");
            }
        }

        public static async Task AddDailyQuestProgress(long userID, QuestData quest, int progress, AbstractDataProvider provider)
        {
            try
            {
                if (await GetDailyQuestProgress(userID, quest.id, provider) == null)
                {
                    await provider.Insert("daily_quest_completion", new DailyQuestCompletionInfo()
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
                    await provider.ExecuteQueryNoResult($"UPDATE daily_quest_completion SET progress = progress + {provider.Parameter} WHERE user_id = {provider.Parameter} AND quest_id = {provider.Parameter}", progress, userID, quest.id);
                }

                provider.dailyDataChanges.Add(quest.id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in daily quest add: {ex.Message}");
            }
        }

        public static List<QuestData> GetQuests(int questID = 0, int conditionMode = 0, int conditionType = 0, int questType = 0, bool includeEmptyType = false)
        {
            if (questType == QuestConstants.QUEST_TYPE_DAILY) return GetDailyQuests(questID, conditionMode, conditionType, includeEmptyType);

            var allQuests = CSVManager.MainQuests.Concat(CSVManager.TrainingQuests).Concat(CSVManager.AchievementQuests);

            // filter
            if (questID != 0) allQuests = allQuests.Where(x => x.id == questID);
            if (conditionMode != 0) allQuests = allQuests.Where(x => x.conditionMode == conditionMode);
            if (conditionType != 0) allQuests = allQuests.Where(x => x.conditionType == conditionType || (x.conditionType == 0 && includeEmptyType));
            if (questType != 0) allQuests = allQuests.Where(x => x.type == questType);

            return allQuests.ToList();
        }

        public static List<EventQuestData> GetEventQuests(int questID = 0, int conditionMode = 0, int conditionType = 0, int questType = 0)
        {
            var ts = CSPSUtil.GetShortTimestamp();
            var allQuests = CSVManager.EventQuests.Where(x => ts < CSVManager.EventList[x.eventID].end);

            // filter
            if (questID != 0) allQuests = allQuests.Where(x => x.questID == questID);
            if (conditionMode != 0) allQuests = allQuests.Where(x => x.conditionMode == conditionMode);
            if (conditionType != 0) allQuests = allQuests.Where(x => x.conditionType == conditionType);

            return allQuests.ToList();
        }

        public static async Task SetQuestProgressWithType(long userID, int progress, AbstractDataProvider provider, int questID = 0, int conditionMode = 0, int conditionType = 0, bool includeEmptyType = false)
        {
            if (questID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested quest update would target all quests!!");
            }

            await MissionManager.SetGuardianMissionProgressWithType(userID, progress, provider, questID, conditionMode, conditionType, includeEmptyType);
            await SetDailyQuestProgressWithType(userID, progress, provider, questID, conditionMode, conditionType, includeEmptyType);
            await SetQuestProgress(userID, GetQuests(questID, conditionMode, conditionType, includeEmptyType: includeEmptyType), progress, provider);
            await SetEventQuestProgress(userID, GetEventQuests(questID, conditionMode, conditionType), progress, provider);
        }

        public static async Task SetQuestProgress(long userID, List<QuestData> quests, int progress, AbstractDataProvider provider)
        {
            foreach (var quest in quests)
            {
                if (await quest.IsOpen(userID, provider))
                    await SetQuestProgress(userID, quest, progress, provider);
                else
                    Console.WriteLine($"Quests :: Skipping update for quest with ID {quest.id} because unlock condition is not met: {quest.unlockType}, {quest.unlockRequirement}");
            }
        }

        public static async Task SetQuestProgress(long userID, QuestData quest, int progress, AbstractDataProvider provider)
        {
            try {
                if (await GetQuestProgress(userID, quest.id, provider) == null)
                {
                    await provider.Insert("quests", new QuestInfo()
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
                    await provider.ExecuteQueryNoResult($"UPDATE quests SET progress = {provider.Parameter} WHERE user_id = {provider.Parameter} AND id = {provider.Parameter} AND type = {provider.Parameter}", progress, userID, quest.id, quest.type);
                }

                provider.questDataChanges.Add(quest.id);

                if (quest.type == QuestConstants.QUEST_TYPE_MAIN)
                {
                    // unlock subsequent main quests
                    foreach (var nextQuest in GetQuests().Where(x => x.unlockType == QuestData.UnlockType.CLEAR_PREV && x.unlockRequirement == quest.id))
                    {
                        await AddQuestProgress(userID, nextQuest, 0, provider, unlock: false);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in main quest set: {ex.Message}");
            }
        }

        public static async Task AddQuestProgressWithType(long userID, int progress, AbstractDataProvider provider, int questID = 0, int conditionMode = 0, int conditionType = 0, bool includeEmptyType = false)
        {
            if (questID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested quest update would target all quests!!");
            }

            await MissionManager.AddGuardianMissionProgressWithType(userID, progress, provider, questID, conditionMode, conditionType, includeEmptyType);
            await AddDailyQuestProgressWithType(userID, progress, provider, questID, conditionMode, conditionType, includeEmptyType);
            await AddQuestProgress(userID, GetQuests(questID, conditionMode, conditionType, includeEmptyType: includeEmptyType), progress, provider);
            await AddEventQuestProgress(userID, GetEventQuests(questID, conditionMode, conditionType), progress, provider);
        }

        public static async Task AddQuestProgress(long userID, List<QuestData> quests, int progress, AbstractDataProvider provider)
        {
            foreach (var quest in quests)
            {
                if (await quest.IsOpen(userID, provider))
                    await AddQuestProgress(userID, quest, progress, provider);
                else
                    Console.WriteLine($"Quests :: Skipping update for quest with ID {quest.id} because unlock condition is not met: {quest.unlockType}, {quest.unlockRequirement}");
            }
        }

        public static async Task AddQuestProgress(long userID, QuestData quest, int progress, AbstractDataProvider provider, bool unlock = true)
        {
            try 
            { 
                if (await GetQuestProgress(userID, quest.id, provider) == null)
                {
                    await provider.Insert("quests", new QuestInfo()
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
                    await provider.ExecuteQueryNoResult($"UPDATE quests SET progress = progress + {provider.Parameter} WHERE user_id = {provider.Parameter} AND id = {provider.Parameter} AND type = {provider.Parameter}", progress, userID, quest.id, quest.type);
                }

                provider.questDataChanges.Add(quest.id);

                // unlock subsequent main quests
                if (quest.type == QuestConstants.QUEST_TYPE_MAIN && unlock)
                {
                    foreach (var nextQuest in GetQuests().Where(x => x.unlockType == QuestData.UnlockType.CLEAR_PREV && x.unlockRequirement == quest.id))
                    {
                        await AddQuestProgress(userID, nextQuest, 0, provider, unlock: false);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in main quest add: {ex.Message}");
            }
        }

        public static async Task CompleteQuest(long userID, int questID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE quests SET received_reward = true WHERE user_id = {provider.Parameter} AND id = {provider.Parameter}", userID, questID);
            provider.questDataChanges.Add(questID);

            // clear the chapter main quest if applicable
            var questDetail = GetQuests(questID: questID).FirstOrDefault();
            if (questDetail != null && questDetail.type == QuestConstants.QUEST_TYPE_MAIN)
            {
                await AddQuestProgressWithType(userID, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_CLEAR_CHAPTER_QUESTS, conditionType: questDetail.group
                );
            }
        }

        public static async Task<List<DailyQuestCompletionInfo>> GetAllDailyQuestProgress(long userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            var missions = await provider.ExecuteQuery<DailyQuestCompletionInfo>($"SELECT * FROM daily_quest_completion WHERE user_id = {provider.Parameter} AND insert_time >= {provider.Parameter}", userID, timestamp);
            return missions;
        }

        public static async Task<List<QuestProgressObj>> GetAllDailyQuests(long userID, AbstractDataProvider provider)
        {
            var dailyProgress = await GetAllDailyQuestProgress(userID, provider);
            var dailyQuests = QuestProgressObj.FromQuestInfo(dailyProgress);
            foreach (var quest in CSVManager.DailyQuests)
            {
                if (!dailyQuests.Any(x => x.ID == quest.id) && await quest.IsOpen(userID, provider))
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

        public static async Task CompleteDailyQuest(long userID, int questID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            await provider.ExecuteQueryNoResult($"UPDATE daily_quest_completion SET is_cleared = true WHERE user_id = {provider.Parameter} AND quest_id = {provider.Parameter} AND insert_time >= {provider.Parameter}", userID, questID, timestamp);
            provider.dailyDataChanges.Add(questID);
        }

        public static async Task SetEventQuestProgress(long userID, List<EventQuestData> quests, int progress, AbstractDataProvider provider)
        {
            foreach (var quest in quests)
            {
                await SetEventQuestProgress(userID, quest, progress, provider);
            }
        }

        public static async Task SetEventQuestProgress(long userID, EventQuestData quest, int progress, AbstractDataProvider provider)
        {
            try 
            {
                if (await GetEventQuestProgress(userID, quest.eventID, quest.questID, provider) == null)
                {
                    await provider.Insert("event_quests", new EventQuestInfo()
                    {
                        UserID = userID,
                        EventID = quest.eventID,
                        QuestID = quest.questID,
                        Progress = Math.Min(progress, quest.requirement)
                    });
                }
                else
                {
                    await provider.ExecuteQueryNoResult($"UPDATE event_quests SET progress = {provider.Parameter} WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND quest_id = {provider.Parameter}", progress, userID, quest.eventID, quest.questID);
                }

                if (quest.pointID != 0)
                {
                    await EventManager.AddEventPoints(userID, quest.eventID, quest.pointID, quest.pointsPerProgress * progress, provider);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in event quest set: {ex.Message}");
            }
        }

        public static async Task AddEventQuestProgress(long userID, List<EventQuestData> quests, int progress, AbstractDataProvider provider)
        {
            foreach (var quest in quests)
            {
                await AddEventQuestProgress(userID, quest, progress, provider);
            }
        }

        public static async Task AddEventQuestProgress(long userID, EventQuestData quest, int progress, AbstractDataProvider provider, bool unlock = true)
        {
            try 
            {
                if (await GetEventQuestProgress(userID, quest.eventID, quest.questID, provider) == null)
                {
                    await provider.Insert("event_quests", new EventQuestInfo()
                    {
                        UserID = userID,
                        EventID = quest.eventID,
                        QuestID = quest.questID,
                        Progress = Math.Min(progress, quest.requirement)
                    });
                }
                else
                {
                    await provider.ExecuteQueryNoResult($"UPDATE event_quests SET progress = progress + {provider.Parameter} WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND quest_id = {provider.Parameter}", progress, userID, quest.eventID, quest.questID);
                }

                if (quest.pointID != 0)
                {
                    await EventManager.AddEventPoints(userID, quest.eventID, quest.pointID, quest.pointsPerProgress * progress, provider);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in event quest add: {ex.Message}");
            }
        }

        public static async Task<EventQuestInfo?> GetEventQuestProgress(long userID, int eventID, int questID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<EventQuestInfo>($"SELECT * FROM event_quests WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND quest_id = {provider.Parameter}", userID, eventID, questID);
            if (results.Count == 0) return null;
            return results[0];
        }
    }
}