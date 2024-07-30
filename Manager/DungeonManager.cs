using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class DungeonManager
    {
        public static List<DungeonLimitInfo> GetDungeonLimitsByUserID(int userID, AbstractDataProvider provider)
        {
            // reset dungeon limits if the reset time has passed
            TryResetDungeonLimits(userID, provider);

            var results = provider.ExecuteQuery<DungeonLimitInfo>($"SELECT * FROM dungeon_limits WHERE user_id = {provider.Parameter}", userID);
            foreach (var result in results)
            {
                result.LimitCount = CSVManager.GetDungeonLimitCount(result.LimitID);
            }
            return results;
        }

        public static void TryResetDungeonLimits(int userID, AbstractDataProvider provider)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            provider.ExecuteQueryNoResult($"UPDATE dungeon_limits SET purchase_count = 0, reset_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND reset_time < {provider.Parameter}",
                timestamp, userID, timestamp);
        }

        public static List<ChapterStarRewardInfo> GetChapterStarRewards(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<ChapterStarRewardInfo>($"SELECT * FROM chapter_rewards WHERE user_id = {provider.Parameter}", userID);
        }
    }
}