using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetEquipmentRelicEnchantResponse : GenericResponseParams
    {
        public EquipmentInfo EquipmentObj { get; set; }
    }
}