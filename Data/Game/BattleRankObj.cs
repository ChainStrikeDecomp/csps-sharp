using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class BattleRankObj
{
    public int UserID { get; set; }
    public string Nickname { get; set; }
    public int Rank { get; set; }
    public int Score { get; set; }
    public int Level { get; set; }
    public string GuildName { get; set; }

    public static List<BattleRankObj> FromInfo(List<PvPBattleRankUserInfo> info)
    {
        return info.Select(FromInfo).ToList();
    }

    public static BattleRankObj FromInfo(PvPBattleRankUserInfo info)
    {
        return new()
        {
            UserID = (int)info.UserID,
            Nickname = info.Nickname,
            Rank = info.Rank,
            Score = info.Score,
            Level = info.Level,
            GuildName = info.GuildName ?? string.Empty
        };
    }
}
