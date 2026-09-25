using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCharEquipmentInstallRequest : GenericRequestParams
    {
        public int CharUid { get; set; }
        public int EquipmentUid { get; set; }
        public int RelicLocation { get; set; }
    }
}