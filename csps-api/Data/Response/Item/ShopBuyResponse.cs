using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class ShopBuyResponse : GenericResponseParams
    {
        public List<RewardItem> RewardItemList { get; set; }
        public List<ShopObj> ShopList { get; set; }
    }
}