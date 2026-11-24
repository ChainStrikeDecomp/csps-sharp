using CSPS.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class WorldBossMainSeasonInfo
{
    public int ID { get; set; }
    public long StartTime { get; set; }
    public long EndTime { get; set; }
    public WorldBossMainStep CurrentStep { get; set; }
    public long NextStepTime { get; set; }
}
