using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class EventClaimInfo
{
    public long UserID { get; set; }
    public int EventID { get; set; }
    public int ClaimID { get; set; }
    public int ClaimCount { get; set; }
}
