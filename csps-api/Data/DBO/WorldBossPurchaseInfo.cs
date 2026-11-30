using CSPS.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class WorldBossPurchaseInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public WorldBossPurchaseType PurchaseType { get; set; }
    public int PurchaseCount { get; set; }
}
