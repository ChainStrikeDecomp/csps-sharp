using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class WorldBossSeasonRankInfo
{
    public int Rank { get; set; }
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public long TotalDamage { get; set; }
}
