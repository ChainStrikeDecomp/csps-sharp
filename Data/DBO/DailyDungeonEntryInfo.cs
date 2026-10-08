using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class DailyDungeonEntryInfo
{
    public long UserID { get; set; }
    public int WinCount { get; set; }
    public bool ReceivedReward { get; set; }
    public long UpdateTime { get; set; }
}
