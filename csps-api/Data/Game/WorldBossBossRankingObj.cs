using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class WorldBossBossRankingObj
{
    public int BossID { get; set; }
    public WorldBossRankObj MyInfo { get; set; }
    public List<WorldBossPlayerRankObj> RankList { get; set; }
}
