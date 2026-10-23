using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetEquipmentAwakenResponse : GenericResponseParams
    {
        public EquipmentInfo Equipment { get; set; }
    }
}