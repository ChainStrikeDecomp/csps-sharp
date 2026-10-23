using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CronusSeasonObj
{
    public int Season { get; set; }
    public long StartTime { get; set; }
    public long EndTime { get; set; }

    public static CronusSeasonObj FromInfo(CronusSeasonInfo info)
    {
        return new()
        {
            Season = info.Season,
            StartTime = info.StartTime,
            EndTime = info.EndTime
        };
    }
}
