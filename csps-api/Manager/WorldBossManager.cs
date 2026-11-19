using CSPS.Data.DBO;
using CSPS.Shared;

namespace CSPS.Manager
{
    public class WorldBossManager
    {
        public static async Task UpdateSeason(AbstractDataProvider provider)
        {
            // this is responsible for progressing main/attack seasons, and creating new ones as needed.
            // 1. check if a main season exists; create it if not, with a 7-day timespan.
            // 2. check if the current main season has reached its progression timestamp.
            // 2a. if the main season moves from pre->season, create a new attack season for the target boss.
            // 3. check if the current attack season has reached its progression timestamp.

            // TODO: do not know how world boss difficulty works.

            var mainSeason = await GetMainSeason(provider);
            if (mainSeason == null)
            {
                await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {GameConstants.WORLD_BOSS_POST_MAIN_STEP}");
                mainSeason = await provider.Insert("world_boss_seasons", new WorldBossMainSeasonInfo()
                {
                    StartTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetThisWeekTimestamp()),
                    EndTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetNextWeekTimestamp()),
                    CurrentStep = GameConstants.WORLD_BOSS_PRE_STEP,
                    NextStepTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetThisWeekTimestamp() + (TimeSpan.TicksPerHour * 6))
                }, new[] { "id" });
            }

            // to handle cases where we need to progress the season to catch up, simulate each main season progress step until we're in the right step.
            var timestamp = CSPSUtil.GetShortTimestamp();
            while (mainSeason != null && mainSeason.NextStepTime < timestamp)
            {
                // PRE -> SEASON
                // update the main season step; set the next step time to 2 days; create an attack season
                if (mainSeason.CurrentStep == GameConstants.WORLD_BOSS_PRE_STEP)
                {
                    var attackStartTimestamp = mainSeason.NextStepTime;
                    var attackEndTimestamp = mainSeason.NextStepTime + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerDay * 2);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {GameConstants.WORLD_BOSS_ACTIVE_STEP}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", attackEndTimestamp, mainSeason.ID);
                    // boss ID is based on the day of the week.
                    var nextDay = (int) new DateTime(CSPSUtil.ToLongTimestamp(attackStartTimestamp)).DayOfWeek + 1;
                    var mainBossID = CSPSUtil.GetRandomItem(CSVManager.WorldBoss.Where(x => x.day == nextDay), x => 1).bossID;
                    var attackBossID = CSVManager.WorldBossAttack.First(x => x.difficulty == 3 && x.mainBossID == mainBossID).attackBossID;
                    await provider.Insert("world_boss_attacks", new WorldBossAttackSeasonInfo()
                    {
                        StartTime = attackStartTimestamp,
                        EndTime = attackEndTimestamp,
                        IconTime = attackEndTimestamp,
                        BossId = attackBossID,
                        CurrentStep = GameConstants.WORLD_BOSS_PRE_STEP,
                        NextStepTime = attackStartTimestamp + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerHour),
                        // this doesn't seem to be in any table. we may need to compute this from active user count. static values make no sense.
                        BossHp = 100000000,
                        Damage = 0,
                        LastUserId = 0,
                        MainSeason = mainSeason.ID
                    }, new[] { "id" });
                }

                // SEASON -> SEASON
                // determine whether to use 1-day or 2-day season; then create another attack season
                else if (mainSeason.CurrentStep == GameConstants.WORLD_BOSS_ACTIVE_STEP)
                {
                    // close all attack seasons
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET current_step = {GameConstants.WORLD_BOSS_POST_STEP} WHERE main_season = {provider.Parameter}", mainSeason.ID);
                    // create a new season
                    var attackStartTimestamp = mainSeason.NextStepTime;
                    var attackEndTimestamp = mainSeason.NextStepTime + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerDay * 2);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", attackEndTimestamp, mainSeason.ID);
                    // day 7's attack is only 1 day long.
                    var nextDay = (int)new DateTime(CSPSUtil.ToLongTimestamp(attackStartTimestamp)).DayOfWeek + 1;
                    if (nextDay == 7)
                    {
                        attackEndTimestamp = mainSeason.EndTime;
                    }
                    // boss ID is based on the day of the week.
                    var mainBossID = CSPSUtil.GetRandomItem(CSVManager.WorldBoss.Where(x => x.day == nextDay), x => 1).bossID;
                    var attackBossID = CSVManager.WorldBossAttack.First(x => x.difficulty == 3 && x.mainBossID == mainBossID).attackBossID;
                    await provider.Insert("world_boss_attacks", new WorldBossAttackSeasonInfo()
                    {
                        StartTime = attackStartTimestamp,
                        EndTime = attackEndTimestamp,
                        IconTime = attackEndTimestamp,
                        BossId = attackBossID,
                        CurrentStep = GameConstants.WORLD_BOSS_PRE_STEP,
                        NextStepTime = attackStartTimestamp + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerHour),
                        // this doesn't seem to be in any table. we may need to compute this from active user count. static values make no sense.
                        BossHp = 100000000,
                        Damage = 0,
                        LastUserId = 0,
                        MainSeason = mainSeason.ID
                    }, new[] { "id" });
                }

                mainSeason = await GetMainSeason(provider);
            }

            var attackSeason = await GetAttackSeason(provider);
            while (attackSeason != null && attackSeason.NextStepTime < timestamp)
            {
                // PRE -> SEASON
                // update the step.
                if (attackSeason.CurrentStep == GameConstants.WORLD_BOSS_PRE_STEP)
                {
                    var attackStartTimestamp = attackSeason.NextStepTime;
                    var attackEndTimestamp = attackSeason.EndTime - CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerHour * 2);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET current_step = {GameConstants.WORLD_BOSS_ACTIVE_STEP}, next_step_time = {provider.Parameter}, damage = 0 WHERE id = {provider.Parameter}", attackEndTimestamp, attackSeason.Id);
                }
                // SEASON -> POST
                else if (attackSeason.CurrentStep == GameConstants.WORLD_BOSS_ACTIVE_STEP)
                {
                    var attackStartTimestamp = attackSeason.NextStepTime;
                    var attackEndTimestamp = attackSeason.EndTime;
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET current_step = {GameConstants.WORLD_BOSS_POST_STEP}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", attackEndTimestamp, attackSeason.Id);
                }

                attackSeason = await GetAttackSeason(provider);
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
            var mainSeason = await GetMainSeason(provider);
            var timestamp = CSPSUtil.GetShortTimestamp();
            var result = await provider.ExecuteQuery<WorldBossAttackSeasonInfo>($"SELECT * FROM world_boss_attacks WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter} AND main_season = {provider.Parameter}", timestamp, timestamp, mainSeason?.ID ?? 0);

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
    }
}