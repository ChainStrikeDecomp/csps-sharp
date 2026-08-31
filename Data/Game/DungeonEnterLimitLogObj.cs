using System.Collections.Generic;

namespace CSPS.Data.Game
{
    public class DungeonEnterLimitLogObj
    {
        public int LimitId { get; set; }
        public int LimitCount { get; set; }
        public int PurchaseCount { get; set; }
        public long ResetTime { get; set; }
    }
}