using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetBattleDeckResponse : GenericResponseParams
    {
        public List<BattleDeckInfo> DeckList { get; set; }
    }
}