using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetEventCraftingClaimResponse : GenericResponseParams
    {
        public EquipmentObj Equipment { get; set; }
    }
}