using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SellEquipmentRequest : GenericRequestParams
    {
        public List<int> EquipmentUidList { get; set; }
        public bool Force { get; set; }
    }
}