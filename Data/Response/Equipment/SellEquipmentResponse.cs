using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SellEquipmentResponse : GenericResponseParams
    {
        public List<EquipmentInfo> EquipmentList { get; set; }
    }
}