using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class WorldBossSeasonUsageObj
{
    public int BossID { get; set; }
    public int Season { get; set; }
    public long BestDamage { get; set; }
    public int Rank { get; set; }
    public int DeltaRank { get; set; }
    public List<WorldBossCharStatsObj> CharList { get; set; }
}

public class WorldBossCharStatsObj
{
    public int CharID { get; set; }
    public int Level { get; set; }
    public int ToDamage { get; set; }
    public int Assist { get; set; }
    public int Heal { get; set; }
    public int CostumeID { get; set; }

    public static List<WorldBossCharStatsObj> FromInfo(List<WorldBossCharacterStatAggregate> stats)
    {
        return stats.Select(x => new WorldBossCharStatsObj()
        {
            CharID = x.CharID,
            Level = x.Level,
            ToDamage = x.Damage,
            Assist = x.Assist,
            Heal = x.Heal,
            CostumeID = x.Costume
        }).ToList();
    }
}