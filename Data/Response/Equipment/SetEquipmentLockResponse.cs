using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetEquipmentLockResponse : GenericResponseParams
    {
        public EquipmentInfo Equipment { get; set; }
    }
}