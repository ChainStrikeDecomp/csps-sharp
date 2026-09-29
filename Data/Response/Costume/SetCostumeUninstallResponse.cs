using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetCostumeUninstallResponse : GenericResponseParams
    {
        public CharacterCostumeObj CostumeObj { get; set; }
    }
}