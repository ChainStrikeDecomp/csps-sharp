using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class WorldBossRecordObj
{
    public WorldBossSeasonRankObj SeasonRecord { get; set; }
    public List<WorldBossRankObj> BossRecord { get; set; }

    public static WorldBossRecordObj FromInfo(WorldBossSeasonRankInfo season, List<WorldBossDamageRankInfo> boss)
    {
        var result = new WorldBossRecordObj()
        {
            SeasonRecord = new()
            {
                SeasonDamage = season.TotalDamage,
                Rank = season.Rank
            },
            BossRecord = new()
        };

        foreach(var record in boss)
        {
            result.BossRecord.Add(new()
            {
                BossID = record.BossID,
                BestDamage = record.BestDamage,
                Rank = record.Rank
            });
        }

        return result;
    }
}

// this is SUM(world_boss_damage.total_damage) for the season.
public class WorldBossSeasonRankObj
{
    public long SeasonDamage { get; set; }
    public int Rank { get; set; }
}

// this is world_boss_damage.
public class WorldBossRankObj
{
    public int BossID { get; set; }
    public long BestDamage { get; set; }
    public int Rank { get; set; }
}