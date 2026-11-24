using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class PvPBattleRewardInfo
{
    public int SeasonID { get; set; }
    public long UserID { get; set; }
    public int CalculateScore { get; set; }
    public int CalculateRank { get; set; }
    public bool RewardState { get; set; }
}
