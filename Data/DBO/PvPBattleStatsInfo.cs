using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class PvPBattleStatsInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public BattleStatsType Type { get; set; }
    public int StartingScore { get; set; }
    public int WinCount { get; set; }
    public int LoseCount { get; set; }
    public int NexusWins { get; set; }
    public int NexusLosses { get; set; }
    public int EnemiesKilled { get; set; }
    public int ArmiesKilled { get; set; }
    public int HonorGained { get; set; }
    public int ScoreGained { get; set; }
}

public enum BattleStatsType
{
    DEFENSE = 1,
    ATTACK = 2
};