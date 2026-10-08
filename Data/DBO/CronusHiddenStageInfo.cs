using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CronusHiddenStageInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int Grade { get; set; }
    public int StageID { get; set; }
    public int State { get; set; }
    public int MaxWave { get; set; }
    public int Entries { get; set; }
    public int BestTime { get; set; }
    public int StartTime { get; set; }
    public int EndTime { get; set; }
}
