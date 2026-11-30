using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.CSV;

public class WorldBossAttackData
{
    public int attackBossID;
    public int difficulty;
    public int mainBossID;
    public int joinReward;
    public int killReward;
    public List<int> clearReward;
}
