using CSPS.Data.DBO;
using CSPS.Shared;

namespace CSPS.Manager
{
    public class WorldBossManager
    {
        public static async Task UpdateSeason(AbstractDataProvider provider)
        {
            // this is responsible for progressing main seasons.
            var mainSeason = await GetMainSeason(provider);
            if (mainSeason == null)
            {
                await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {GameConstants.WORLD_BOSS_POST_STEP}");
                mainSeason = await provider.Insert("world_boss_seasons", new WorldBossMainSeasonInfo()
                {
                    StartTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetThisWeekTimestamp()),
                    EndTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetNextWeekTimestamp()),
                    CurrentStep = GameConstants.WORLD_BOSS_PRE_STEP,
                    NextStepTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetThisWeekTimestamp() + (TimeSpan.TicksPerHour * 12))
                }, new[] { "id" });
            }

            // TODO: we need to update user worldboss data to set reward availability
            var timestamp = CSPSUtil.GetShortTimestamp();
            if (mainSeason != null && mainSeason.NextStepTime < timestamp)
            {
                // PRE -> SEASON
                // update the main season step, and set the season end time to EndTime - 12 hours
                if (mainSeason.CurrentStep == GameConstants.WORLD_BOSS_PRE_STEP)
                {
                    var nextStepTime = mainSeason.EndTime - CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerHour * 12);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {GameConstants.WORLD_BOSS_ACTIVE_STEP}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);
                }

                // SEASON -> POST
                // point to the end time.
                if (mainSeason.CurrentStep == GameConstants.WORLD_BOSS_ACTIVE_STEP)
                {
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {GameConstants.WORLD_BOSS_POST_STEP}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", mainSeason.EndTime, mainSeason.ID);
                }
            }
        }

        public static async Task<WorldBossMainSeasonInfo?> GetMainSeason(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            var result = await provider.ExecuteQuery<WorldBossMainSeasonInfo>($"SELECT * FROM world_boss_seasons WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", timestamp, timestamp);

            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<WorldBossAttackSeasonInfo> GetAttackSeason(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            var result = await provider.ExecuteQuery<WorldBossAttackSeasonInfo>($"SELECT * FROM world_boss_attacks WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", timestamp, timestamp);

            if (result.Count == 0)
            {
                return new();
            }
            return result[0];
        }

        public static async Task<List<WorldBossBanInfo>> GetBanList(int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossBanInfo>($"SELECT * FROM world_boss_bans WHERE season_id = {provider.Parameter}", seasonID);
            return result;
        }

        public static async Task<WorldBossSeasonRankInfo?> GetSeasonRecord(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossSeasonRankInfo>($"SELECT * FROM world_boss_season_rank WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);

            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<WorldBossDamageRankInfo>> GetSeasonBossRecord(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossDamageRankInfo>($"SELECT * FROM world_boss_season_rank WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            return result;
        }

        public static async Task<WorldBossDamageInfo?> GetSeasonBossRecord(long userID, int seasonID, int bossID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossDamageInfo>($"SELECT * FROM world_boss_damage WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND boss_id = {provider.Parameter}", userID, seasonID, bossID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<DBMax> GetBestBossDamage(long userID, int bossID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<DBMax>($"SELECT MAX(best_damage) FROM world_boss_damage WHERE user_id = {provider.Parameter} AND boss_id = {provider.Parameter}", userID, bossID);
            return result[0];
        }
    }
}