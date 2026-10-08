using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CronusProgressInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int Grade { get; set; }
    public int BestFloor { get; set; }
    public int ReviveCount { get; set; }
    public long NextReviveTime { get; set; }
}
