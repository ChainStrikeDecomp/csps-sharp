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

        public static List<StageClearInfo> GetStageClearListByUserID(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<StageClearInfo>($"SELECT * FROM stage_clear WHERE user_id = {provider.Parameter}", userID);
        }

        public static List<StageProgressInfo> GetStageProgressListByUserID(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<StageProgressInfo>($"SELECT * FROM stage_progress WHERE user_id = {provider.Parameter}", userID);
        }

        public static List<CombinedStageClearInfo> GetStageClearListWithProgressByUserID(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CombinedStageClearInfo>($@"
                SELECT c.user_id, c.stage_id, c.stage_grade, c.chapter_id, c.best_turn_count, c.best_clear_time, c.clear_rank,
                c.rank_reward_item_id, c.first_clear_reward, p.dungeon_unique_key, p.continue_count, p.use_friend_char,
                p.start_time, p.end_time
                FROM stage_clear c 
                INNER JOIN stage_progress p ON c.dungeon_unique_key = p.dungeon_unique_key 
                WHERE c.user_id = {provider.Parameter}
            ", userID);
        }
    }
}