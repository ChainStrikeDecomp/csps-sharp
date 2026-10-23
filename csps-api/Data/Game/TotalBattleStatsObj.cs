using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class TotalBattleStatsObj
{
    public int Type { get; set; }
    public int StartScore { get; set; }
    public int WinCount { get; set; }
    public int GainScore { get; set; }
    public int LoseCount { get; set; }
    public int NexusWinCount { get; set; }
    public int NexusLoseCount { get; set; }
    public int EnemyKillCount { get; set; }
    public int ArmyKillCount { get; set; }
    public int GainHonorPoint { get; set; }

    public static List<TotalBattleStatsObj> FromInfo(List<PvPBattleStatsInfo> info)
    {
        return info.Select(FromInfo).ToList();
    }

    public static TotalBattleStatsObj FromInfo(PvPBattleStatsInfo info)
    {
        return new()
        {
            Type = (int)info.Type,
            StartScore = info.StartingScore,
            WinCount = info.WinCount,
            GainScore = info.ScoreGained,
            LoseCount = info.LoseCount,
            NexusWinCount = info.NexusWins,
            NexusLoseCount = info.NexusLosses,
            EnemyKillCount = info.EnemiesKilled,
            ArmyKillCount = info.ArmiesKilled,
            GainHonorPoint = info.HonorGained
        };
    }
}
