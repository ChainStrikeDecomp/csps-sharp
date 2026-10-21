using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetManagedDeckRequest : GenericRequestParams
    {
        public int ChapterID { get; set; }
        public List<List<BattleDeckObj>> DeckList { get; set; }
    }
}