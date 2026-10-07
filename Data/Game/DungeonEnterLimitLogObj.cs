using CSPS.Data.DBO;
using CSPS.Manager;
using System.Collections.Generic;

namespace CSPS.Data.Game
{
    public class DungeonEnterLimitLogObj
    {
        public int LimitId { get; set; }
        public int LimitCount { get; set; }
        public int PurchaseCount { get; set; }
        public long ResetTime { get; set; }

        public static DungeonEnterLimitLogObj FromInfo(DungeonLimitInfo info)
        {
            var limits = CSVManager.DungeonLimits.First(x => x.id == info.LimitID && x.purchaseCount == info.PurchaseCount);
            return new()
            {
                LimitId = info.LimitID,
                LimitCount = limits.entries - info.EntryCount,
                PurchaseCount = info.PurchaseCount,
                ResetTime = info.ResetTime
            };
        }

        public static List<DungeonEnterLimitLogObj> FromInfo(List<DungeonLimitInfo> info)
        {
            return info.Select(FromInfo).ToList();
        }
    }
}