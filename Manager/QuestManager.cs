using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class QuestManager
    {
        public static List<TutorialInfo> GetCompletedTutorialsByUserID(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<TutorialInfo>($"SELECT * FROM tutorials WHERE user_id = {provider.Parameter}", userID);
        }

        public static List<QuestInfo> GetQuestAchievementsByUserID(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<QuestInfo>($"SELECT * FROM quests WHERE user_id = {provider.Parameter}", userID);
        }
    }
}