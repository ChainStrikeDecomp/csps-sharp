using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class WorldBossRewardInfo
{
    public int SeasonID { get; set; }
    public long UserID { get; set; }
    public int RewardType { get; set; }
    public long CalculateDamage { get; set; }
    public int CalculateRank { get; set; }
    public bool RewardState { get; set; }
}

public class WorldBossAttackRewardInfo
{
    public int SeasonID { get; set; }
    public long UserID { get; set; }
    public WorldBossAttackRewardType RewardType { get; set; }
    public long CalculateScore { get; set; }
    public int CalculateRank { get; set; }
    public bool RewardState { get; set; }
}

public enum WorldBossAttackRewardType
{
    DAMAGE = 1,
    JOIN = 2,
    KILL = 3
}
