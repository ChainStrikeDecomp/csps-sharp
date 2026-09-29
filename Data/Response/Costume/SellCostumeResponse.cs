using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SellCostumeResponse : GenericResponseParams
    {
        public List<CharacterCostumeObj> CostumeList { get; set; }
    }
}