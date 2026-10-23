using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class BattleRankStatsObj
{
    public int Type { get; set; }
    public int PrevScore { get; set; }
    public int PrevRank { get; set; }
    public int TopScore { get; set; }
    public int TopRank { get; set; }
    public long UpdateTime { get; set; }

    public static BattleRankStatsObj FromInfo(PvPBattleRankUserInfo? previous, PvPBattleRankUserInfo? best, long timestamp)
    {
        return new()
        {
            Type = 2,
            PrevScore = previous?.Score ?? 0,
            PrevRank = previous?.Rank ?? 1,
            TopScore = best?.Score ?? 0,
            TopRank = best?.Rank ?? 1,
            UpdateTime = timestamp
        };
    }
}
