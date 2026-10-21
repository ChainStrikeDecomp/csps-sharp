using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetManagedDeckResponse : GenericResponseParams
    {
        public List<List<BattleDeckObj>> DeckList { get; set; }
    }
}