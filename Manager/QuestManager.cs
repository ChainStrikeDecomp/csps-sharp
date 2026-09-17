using CSPS.Data.DBO;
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

        public static List<QuestInfo> GetQuestAchievementsByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<QuestInfo>($"SELECT * FROM quests WHERE user_id = {provider.Parameter}", userID);
        }
    }
}