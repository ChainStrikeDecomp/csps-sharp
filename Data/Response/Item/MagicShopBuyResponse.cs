using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class MagicShopBuyResponse : GenericResponseParams
    {
        public RewardItem RewardItem { get; set; }
        public MagicShopSlotObj MagicShopSlot { get; set; }
    }
}