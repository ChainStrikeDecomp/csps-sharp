using CSPS.Data.DBO;
using CSPS.Data.Game;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetBattleDeckResponse : GenericResponseParams
    {
        public List<List<BattleDeckObj>> DeckList { get; set; }
    }
}