using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class EventProgressInfo
{
    public long UserID { get; set; }
    public int EventID { get; set; }
    public int PointID { get; set; }
    public int PointCount { get; set; }
    public int TotalPointCount { get; set; }
    public long UpdateTime { get; set; }
}
