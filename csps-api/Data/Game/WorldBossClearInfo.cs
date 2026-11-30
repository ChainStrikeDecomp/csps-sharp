using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class WorldBossClearInfo
{
    public int BossID { get; set; }
    public List<WorldBossClearGrade> GradeList { get; set; }
}

public class WorldBossClearGrade
{
    public int GradeID { get; set; }
    public List<CharacterRankObj> CharList { get; set; }
}