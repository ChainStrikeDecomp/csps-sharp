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
    }
}