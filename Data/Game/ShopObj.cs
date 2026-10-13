using CSPS.Data.DBO;
using CSPS.Manager;
using System.Collections.Generic;

namespace CSPS.Data.Game
{
    public class ShopObj
    {
        public int Id { get; set; }
        public int PurchaseCount { get; set; }
        public long DisplayEndTime { get; set; }
        public long LastPurchaseTime { get; set; }
        public long NextRenewalTime { get; set; }

        public static List<ShopObj> FromInfo(List<PurchaseInfo> info)
        {
            return info.Select(FromInfo).ToList();
        }

        public static ShopObj FromInfo(PurchaseInfo info)
        {
            var shopData = CSVManager.ShopDetails[info.ShopID];
            return new()
            {
                Id = info.ShopID,
                PurchaseCount = info.PurchaseCount,
                DisplayEndTime = 0,
                LastPurchaseTime = info.PurchaseTime,
                NextRenewalTime = info.RenewalTime
            };
        }
    }
}