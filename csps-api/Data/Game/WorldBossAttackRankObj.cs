using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class WorldBossAttackRankObj
{
    public long UserID { get; set; }
    public int Index { get; set; }
    public long Score { get; set; }

    public static WorldBossAttackRankObj FromInfo(WorldBossAttackDamageRankInfo? info)
    {
        if (info == null)
        {
            return new();
        }
        return new()
        {
            UserID = info.UserID,
            Index = info.Rank,
            Score = info.TotalDamage
        };
    }

    public static WorldBossAttackRankObj FromInfo(WorldBossAttackJoinRankInfo? info)
    {
        if (info == null)
        {
            return new();
        }
        return new()
        {
            UserID = info.UserID,
            Index = info.Rank,
            Score = info.JoinCount
        };
    }
}

public class WorldBossAttackPlayerRankObj
{
    public long UserID { get; set; }
    public string Nickname { get; set; } = "";
    public string GuildName { get; set; } = "";
    public long Score { get; set; }
    public int Index { get; set; }

    public static List<WorldBossAttackPlayerRankObj> FromInfo(List<WorldBossAttackDamageRankPlayerInfo> info)
    {
        return info.Select(x => new WorldBossAttackPlayerRankObj()
        {
            UserID = x.UserID,
            Nickname = x.Nickname,
            GuildName = x.GuildName,
            Score = x.TotalDamage,
            Index = x.Rank
        }).ToList();
    }

    public static List<WorldBossAttackPlayerRankObj> FromInfo(List<WorldBossAttackJoinRankPlayerInfo> info)
    {
        return info.Select(x => new WorldBossAttackPlayerRankObj()
        {
            UserID = x.UserID,
            Nickname = x.Nickname,
            GuildName = x.GuildName,
            Score = x.JoinCount,
            Index = x.Rank
        }).ToList();
    }
}