using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class StartRankBattleMatchingResponse : GenericResponseParams
    {
        public Dictionary<int, BattleData> BattleListData { get; set; }
    }
}