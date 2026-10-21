using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class PvPBattleRankProgressInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int Score { get; set; }
    public int DailyWins { get; set; }
    public int ConsecutiveWins { get; set; }
    public long WinResetTime { get; set; }
    public long ListResetTime { get; set; }
    public long DailyResetTime { get; set; }
}

public class PvPBattleRankUserProgressInfo
{
    public int Rank { get; set; }
    public int Score { get; set; }
    public int DailyWins { get; set; }
    public int ConsecutiveWins { get; set; }
    public long WinResetTime { get; set; }
    public long ListResetTime { get; set; }
    public long DailyResetTime { get; set; }
}

public class PvPBattleRankUserInfo
{
    public long UserID { get; set; }
    public int Rank { get; set; }
    public int Score { get; set; }
    public string Nickname { get; set; }
    public string GuildName { get; set; }
    public int Level { get; set; }
}