using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class WorldBossSeasonSummaryObj
{
    public WorldBossSeasonkRankObj2 MyInfo { get; set; }
    public List<WorldBossSeasonRankUserInfo> RankList { get; set; }
}

public class WorldBossSeasonkRankObj2
{
    public long BestSeasonDamage { get; set; }
    public int Rank { get; set; }
}