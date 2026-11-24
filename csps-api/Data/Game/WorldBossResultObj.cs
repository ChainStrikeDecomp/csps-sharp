using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class WorldBossResultObj
{
    public List<RewardItem> TotalReward { get; set; }
    public WorldBossSeasonResultObj SeasonReward { get; set; }
    public WorldBossSeasonResultRankObj SeasonRank { get; set; }
    public List<WorldBossSeasonResultBossRankObj> BossRankList { get; set; }
}

public class WorldBossSeasonResultObj
{
    public List<RewardItem> Rank { get; set; }
    public List<RewardItem> Grade { get; set; }
}

public class WorldBossSeasonResultRankObj
{
    public int Season { get; set; }
    public long UserID { get; set; }
    public long SeasonDamage { get; set; }
    public int Rank { get; set; }
}

public class WorldBossSeasonResultBossRankObj
{
    public int Season { get; set; }
    public int BossID { get; set; }
    public long UserID { get; set; }
    public long BestDamage { get; set; }
    public int Rank { get; set; }
    public long CalculateDamage { get; set; }
    public int CalculateRank { get; set; }
}