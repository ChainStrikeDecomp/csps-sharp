using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class WorldBossCharacterStatInfo
{
    public int SeasonID { get; set; }
    public int BossID { get; set; }
    public long UserID { get; set; }
    public string DungeonKey { get; set; }
    public int CharID { get; set; }
    public int Level { get; set; }
    public int Damage { get; set; }
    public int Assist { get; set; }
    public int Heal { get; set; }
    public int Costume { get; set; }
}

public class WorldBossCharacterStatAggregate
{
    public int CharID { get; set; }
    public int Level { get; set; }
    public int Damage { get; set; }
    public int Assist { get; set; }
    public int Heal { get; set; }
    public int Costume { get; set; }
}