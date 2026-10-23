using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class UserBattleRankObj
{
    public int Rank { get; set; }
    public int Score { get; set; }
    public int Successive { get; set; }
    public long SuccessiveTime { get; set; }
    public long BattleListResetTime { get; set; }

    public static UserBattleRankObj FromInfo(PvPBattleRankUserProgressInfo info)
    {
        return new()
        {
            Rank = info.Rank,
            Score = info.Score,
            Successive = info.ConsecutiveWins,
            SuccessiveTime = info.WinResetTime,
            BattleListResetTime = info.ListResetTime
        };
    }
}
