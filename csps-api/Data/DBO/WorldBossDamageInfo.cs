using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class WorldBossDamageInfo
{
    public int SeasonID { get; set; }
    public long UserID { get; set; }
    public int BossID { get; set; }
    public long BestDamage { get; set; }
}

public class WorldBossAttackDamageInfo
{
    public int SeasonID { get; set; }
    public long UserID { get; set; }
    public long BestDamage { get; set; }
    public long TotalDamage { get; set; }
    public int JoinCount { get; set; }
}
