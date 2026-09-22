using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCostumeSlotExtendRequest : GenericRequestParams
    {
        public int GoodsType { get; set; }
        public int Count { get; set; }
    }
}