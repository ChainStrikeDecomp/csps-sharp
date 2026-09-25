using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetEquipmentDisassembleRequest : GenericRequestParams
    {
        public List<int> EquipmentUidList { get; set; }
        public bool Force { get; set; }
    }
}