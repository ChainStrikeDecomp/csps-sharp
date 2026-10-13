using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class ShopInfoResponse : GenericResponseParams
    {
        public List<ShopObj> ShopList { get; set; }
        public MagicShopObj MagicShop { get; set; }
    }
}