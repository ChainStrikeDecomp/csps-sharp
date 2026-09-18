using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class DifficultyRewardInfo
{
    public long UserID { get; set; }
    public int Difficulty { get; set; }
    public long InsertTime { get; set; }
}
