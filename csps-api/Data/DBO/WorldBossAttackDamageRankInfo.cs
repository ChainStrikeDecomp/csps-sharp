using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class WorldBossAttackDamageRankInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public long TotalDamage { get; set; }
    public int Rank { get; set; }
}

public class WorldBossAttackJoinRankInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int JoinCount { get; set; }
    public int Rank { get; set; }
}

public class WorldBossAttackDamageRankPlayerInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public long TotalDamage { get; set; }
    public int Rank { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public string GuildName { get; set; } = string.Empty;
}

public class WorldBossAttackJoinRankPlayerInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int JoinCount { get; set; }
    public int Rank { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public string GuildName { get; set; } = string.Empty;
}