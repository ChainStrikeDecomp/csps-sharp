using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class DungeonManager
    {
        public static async Task<List<DungeonLimitInfo>> GetDungeonLimitsByUserID(long userID, AbstractDataProvider provider)
        {
            // reset dungeon limits if the reset time has passed
            await TryResetDungeonLimits(userID, provider);

            var results = await provider.ExecuteQuery<DungeonLimitInfo>($"SELECT * FROM dungeon_limits WHERE user_id = {provider.Parameter}", userID);
            return results;
        }

        public static async Task<DungeonLimitInfo?> GetDungeonLimit(long userID, int limitID, AbstractDataProvider provider)
        {
            // reset dungeon limits if the reset time has passed
            await TryResetDungeonLimits(userID, provider);

            var results = await provider.ExecuteQuery<DungeonLimitInfo>($"SELECT * FROM dungeon_limits WHERE user_id = {provider.Parameter} AND limit_id = {provider.Parameter}", userID, limitID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task AddLimitPurchase(long userID, int limitID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE dungeon_limits SET purchase_count = purchase_count + 1, entry_count = 0 WHERE user_id = {provider.Parameter} AND limit_id = {provider.Parameter}", userID, limitID);
        }

        public static async Task UpdateDungeonLimitEntryCount(long userID, int limitID, AbstractDataProvider provider)
        {
            var currentLimit = await GetDungeonLimit(userID, limitID, provider);
            if (currentLimit == null)
            {
                await provider.Insert("dungeon_limits", new DungeonLimitInfo()
                {
                    UserID = userID,
                    LimitID = limitID,
                    EntryCount = 1,
                    PurchaseCount = 0,
                    ResetTime = CSPSUtil.GetTomorrowTimestamp()
                });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE dungeon_limits SET entry_count = entry_count + 1 WHERE user_id = {provider.Parameter} AND limit_id = {provider.Parameter}", userID, limitID);
            }
        }

        public static async Task TryResetDungeonLimits(long userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            var tomorrow = CSPSUtil.GetTomorrowTimestamp();

            await provider.ExecuteQueryNoResult($"UPDATE dungeon_limits SET purchase_count = 0, entry_count = 0, reset_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND reset_time <= {provider.Parameter}",
                tomorrow, userID, timestamp);
        }

        public static async Task<List<ChapterStarRewardInfo>> GetChapterStarRewards(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<ChapterStarRewardInfo>($"SELECT * FROM chapter_rewards WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task AddChapterStarReward(long userID, int chapterID, int rankCount, AbstractDataProvider provider)
        {
            await provider.Insert("chapter_rewards", new ChapterStarRewardInfo()
            {
                UserID = userID,
                DungeonChapterID = chapterID,
                RankCount = rankCount,
                InsertTime = CSPSUtil.GetTimestamp()
            });
        }

        public static async Task<List<StageClearInfo>> GetStageClearListByUserID(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<StageClearInfo>($"SELECT * FROM stage_clear WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task<StageClearInfo?> GetStageClearInfoByUserID(long userID, int stageID, AbstractDataProvider provider)
        {
            var clear = await provider.ExecuteQuery<StageClearInfo>($"SELECT * FROM stage_clear WHERE user_id = {provider.Parameter} AND stage_id = {provider.Parameter}", userID, stageID);
            if (clear.Count == 0) return null;
            return clear[0];
        }

        public static async Task<StageClearInfo> CreateStageClearInfoByUserID(long userID, int stageID, string dungeonKey, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<StageClearInfo>(@$"
                INSERT INTO stage_clear (user_id, stage_id, best_turn_count, best_clear_time, clear_rank, dungeon_unique_key)
                VALUES ({provider.Parameter}, {provider.Parameter}, 0, 0, 0, {provider.Parameter})
                RETURNING *",
                userID, stageID, dungeonKey);
            return result[0];
        }

        public static async Task UpdateStageClearDungeonKey(long userID, int stageID, string dungeonKey, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE stage_clear SET dungeon_unique_key = {provider.Parameter} WHERE user_id = {provider.Parameter} AND stage_id = {provider.Parameter}", dungeonKey, userID, stageID);
        }

        public static async Task<List<StageProgressInfo>> GetStageProgressListByUserID(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<StageProgressInfo>($"SELECT * FROM stage_progress WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task<StageProgressInfo> GetStageProgressInfo(string dungeonKey, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<StageProgressInfo>($"SELECT * FROM stage_progress WHERE dungeon_unique_key = {provider.Parameter}", dungeonKey);
            if (results.Count == 0) return new();
            return results[0];
        }

        public static async Task IncreaseDungeonContinueCount(string dungeonKey, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE stage_progress SET continue_count = continue_count + 1 WHERE dungeon_unique_key = {provider.Parameter}", dungeonKey);
        }

        public static async Task<List<CombinedStageClearInfo>> GetStageClearListWithProgressByUserID(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<CombinedStageClearInfo>($@"
                SELECT c.user_id, c.stage_id, c.best_turn_count, c.best_clear_time, c.clear_rank,
                p.dungeon_unique_key, p.continue_count, p.use_friend_char,
                p.start_time, p.end_time
                FROM stage_clear c 
                INNER JOIN stage_progress p ON c.dungeon_unique_key = p.dungeon_unique_key 
                WHERE c.user_id = {provider.Parameter}
            ", userID);
        }

        public static async Task<StageClearInfo> CreateNewDungeonAttempt(long userID, int stageID, bool useFriendChar, AbstractDataProvider provider)
        {
            var dungeonKey = Guid.NewGuid().ToString();
            var timestamp = CSPSUtil.GetShortTimestamp();
            await provider.ExecuteQueryNoResult(@$"
                INSERT INTO stage_progress (dungeon_unique_key, user_id, stage_id, continue_count, use_friend_char, start_time, end_time)
                VALUES ({provider.Parameter}, {provider.Parameter}, {provider.Parameter}, 0, {provider.Parameter}, {provider.Parameter}, 0)",
                dungeonKey, userID, stageID, useFriendChar, timestamp);

            var clearData = await GetStageClearInfoByUserID(userID, stageID, provider);
            if (clearData == null)
            {
                clearData = await CreateStageClearInfoByUserID(userID, stageID, dungeonKey, provider);
            }

            await UpdateStageClearDungeonKey(userID, stageID, dungeonKey, provider);
            clearData.DungeonUniqueKey = dungeonKey;
            return clearData;
        }

        public static async Task CompleteDungeon(string dungeonKey, int turnCount, int clearRank, int clearTime, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            await provider.ExecuteQueryNoResult(@$"
                UPDATE stage_progress SET end_time = {provider.Parameter}
                WHERE dungeon_unique_key = {provider.Parameter}",
                timestamp, dungeonKey);

            await provider.ExecuteQueryNoResult(@$"
                UPDATE stage_clear
                SET best_turn_count = {provider.Parameter}, best_clear_time = {provider.Parameter}, clear_rank = {provider.Parameter}
                WHERE dungeon_unique_key = {provider.Parameter}",
                turnCount, clearTime, clearRank, dungeonKey);
        }

        public static async Task<List<int>> GetAcquiredDifficultyRewards(long userID, AbstractDataProvider provider)
        {
            return (await provider.ExecuteQuery<DifficultyRewardInfo>($"SELECT * FROM difficulty_rewards WHERE user_id = {provider.Parameter}", userID)).Select(x => x.Difficulty).ToList();
        }

        public static async Task AddDifficultyReward(long userID, int difficulty, AbstractDataProvider provider)
        {
            await provider.Insert("difficulty_rewards", new DifficultyRewardInfo()
            {
                UserID = userID,
                Difficulty = difficulty,
                InsertTime = CSPSUtil.GetTimestamp()
            });
        }

        public static async Task<DailyDungeonEntryInfo?> GetDailyDungeonDetail(long userID, AbstractDataProvider provider)
        {
            await TryResetDailyDungeon(userID, provider);

            var results = await provider.ExecuteQuery<DailyDungeonEntryInfo>($"SELECT * FROM daily_dungeon WHERE user_id = {provider.Parameter}", userID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task TryResetDailyDungeon(long userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();

            await provider.ExecuteQueryNoResult($"UPDATE daily_dungeon SET received_reward = false, win_count = 0, update_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND update_time < {provider.Parameter}",
                timestamp, userID, timestamp);
        }

        public static async Task IncreaseDailyWinCount(long userID, AbstractDataProvider provider)
        {
            var currentEntry = await GetDailyDungeonDetail(userID, provider);
            if (currentEntry == null)
            {
                await provider.Insert("daily_dungeon", new DailyDungeonEntryInfo()
                {
                    UserID = userID,
                    WinCount = 1,
                    ReceivedReward = false,
                    UpdateTime = CSPSUtil.GetTimestamp()
                });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE daily_dungeon SET win_count = win_count + 1 WHERE user_id = {provider.Parameter}", userID);
            }
        }

        public static async Task<List<DungeonRankingAggregate>> GetStageRank(int stageID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<DungeonRankingAggregate>($@"
SELECT character_id, COUNT(*) AS count 
FROM dungeon_tracking 
WHERE stage_id = {provider.Parameter}
GROUP BY character_id", stageID);
            return result;
        }

        public static async Task ClearDungeonTracking(long userID, int stageID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM dungeon_tracking WHERE user_id = {provider.Parameter} AND stage_id = {provider.Parameter}", userID, stageID);
        }

        public static async Task AddDungeonTracking(long userID, int stageID, int characterID, AbstractDataProvider provider)
        {
            await provider.Insert("dungeon_tracking", new DungeonRankingInfo()
            {
                UserID = userID,
                StageID = stageID,
                CharacterID = characterID
            }, new string[] { "id", "season_id" });
        }
    }
}