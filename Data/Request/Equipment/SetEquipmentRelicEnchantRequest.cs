using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetEquipmentRelicEnchantRequest : GenericRequestParams
    {
        public int UseBaseCoreId { get; set; }
        public int UseAddItemId { get; set; }
        public int RelicUid { get; set; }
    }
}