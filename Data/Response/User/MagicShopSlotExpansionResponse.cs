using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class MagicShopSlotExpansionResponse : GenericResponseParams
    {
        public MagicShopObj MagicShop { get; set; }
        public MagicShopSlotObj MagicShopSlot { get; set; }
    }
}