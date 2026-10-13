using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class MagicShopBuyRequest : GenericRequestParams
    {
        public int SlotNum { get; set; }
    }
}