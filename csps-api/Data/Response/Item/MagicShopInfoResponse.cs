using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class MagicShopInfoResponse : GenericResponseParams
    {
        public MagicShopObj MagicShop { get; set; }
        public List<MagicShopSlotObj> MagicShopSlotList { get; set; }
    }
}