using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCharEquipmentUninstallRequest : GenericRequestParams
    {
        public int CharUid { get; set; }
        public int EquipmentUid { get; set; }
    }
}