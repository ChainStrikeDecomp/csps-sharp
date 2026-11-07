using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class PvPGradeData
{
    public PVP_GRADE_TYPE id;
    public int grade;
    public int resetScore;
    public int minScore;
    public int maxScore;
    public int honorPoint;
    public int losePoint;
}

public enum PVP_GRADE_TYPE
{
    PVP = 1,
    ARENA = 2,
    GUILD_WAR = 5
}
