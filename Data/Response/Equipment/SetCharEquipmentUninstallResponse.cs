using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetCharEquipmentUninstallResponse : GenericResponseParams
    {
        public CharacterEquipmentObj CharEquipment { get; set; }
    }
}