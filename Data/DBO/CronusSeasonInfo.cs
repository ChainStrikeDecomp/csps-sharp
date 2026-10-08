using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CronusSeasonInfo
{
    public int ID { get; set; }
    public int Season { get; set; }
    public long StartTime { get; set; }
    public long EndTime { get; set; }
}
