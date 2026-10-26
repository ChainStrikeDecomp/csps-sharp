using CSPS.Data.DBO;

namespace CSPS.Manager
{
    public class WorldBossManager
    {
        public static async Task<WorldBossSeasonInfo> GetAttackInfo(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            var result = await provider.ExecuteQuery<WorldBossSeasonInfo>($"SELECT * FROM world_boss_seasons WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", timestamp, timestamp);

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