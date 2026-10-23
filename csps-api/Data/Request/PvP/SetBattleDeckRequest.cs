using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetBattleDeckRequest : GenericRequestParams
    {
        public List<BattleDeckObj> DeckList { get; set; }
    }
}