using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetEquipmentSlotExtendRequest : GenericRequestParams
    {
        public int GoodsType { get; set; }
        public int ExtendCount { get; set; }
    }
}