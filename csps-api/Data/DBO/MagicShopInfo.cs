using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class MagicShopInfo
    {
        public long UserId { get; set; }
        public int SlotCount { get; set; }
        public long UpdateTime { get; set; }
        public int ShopLevel { get; set; }
    }
}