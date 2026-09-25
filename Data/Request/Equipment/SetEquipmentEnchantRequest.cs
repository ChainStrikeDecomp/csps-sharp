using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetEquipmentEnchantRequest : GenericRequestParams
    {
        public int EquipmentUid { get; set; }
    }
}