using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class EventExtraDataInfo
{
    public long UserID { get; set; }
    public int EventID { get; set; }
    public int TrackingID { get; set; }
    public string DataKey { get; set; }
    public string DataValue { get; set; }
}
