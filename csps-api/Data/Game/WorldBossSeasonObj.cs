using CSPS.Data.DBO;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Data.Game;

public class WorldBossSeasonObj
{
    public int Season { get; set; }
    public long StartTime { get; set; }
    public long EndTime { get; set; }
    public List<int> BossID { get; set; }
    public int OpenDay { get; set; }
    public int CurrentStep { get; set; }
    public long NextStepTime { get; set; }

    public static WorldBossSeasonObj FromInfo(WorldBossMainSeasonInfo season)
    {
        var openDay = (int)Math.Ceiling((CSPSUtil.GetShortTimestamp() - season.StartTime) / (double)TimeSpan.SecondsPerDay);
        var activeBosses = CSVManager.WorldBoss.Where(x => x.day == openDay).Select(x => x.bossID).ToList();

        return new()
        {
            Season = season.ID,
            StartTime = season.StartTime,
            EndTime = season.EndTime,
            CurrentStep = GameConstants.WORLD_BOSS_MAIN_STEPS[season.CurrentStep],
            NextStepTime = season.NextStepTime,
            OpenDay = openDay,
            BossID = activeBosses
        };
    }
}
