using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class WorldBossDamageRankInfo
{
    public int Rank { get; set; }
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int BossID { get; set; }
    public long BestDamage { get; set; }
}

public class WorldBossDamageRankUserInfo
{
    public int Rank { get; set; }
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int BossID { get; set; }
    public long BestDamage { get; set; }
    public string Nickname { get; set; }
    public string GuildName { get; set; } = string.Empty;
}
