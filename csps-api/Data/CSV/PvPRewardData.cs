using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.CSV;

public class PvPRewardData
{
    public PVP_GRADE_TYPE type;
    public int grade;
    public int minRank;
    public int maxRank;
    public List<int> rewards;
}
