using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class WorldBossPlayerRankObj
{
    public string Nickname { get; set; }
    public string GuildName { get; set; }
    public long BestDamage { get; set; }
    public int Rank { get; set; }
    public long UserID { get; set; }

    public static List<WorldBossPlayerRankObj> FromInfo(List<WorldBossDamageRankUserInfo> ranking)
    {
        return ranking.Select(x => new WorldBossPlayerRankObj()
        {
            Nickname = x.Nickname,
            GuildName = x.GuildName,
            BestDamage = x.BestDamage,
            Rank = x.Rank,
            UserID = x.UserID
        }).ToList();
    }
}
