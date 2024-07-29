using System;
using System.Text.Json;

namespace CSPS.Data.DBO
{
    public class DungeonLimitInfo
    {
        // from Database
        public int UserID { get; set; }
        public int LimitID { get; set; }
        public int PurchaseCount { get; set; }
        public long ResetTime { get; set; }
        // from CSV
        public int LimitCount { get; set; }
    }
}