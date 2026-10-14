using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class DungeonClearInfoResponse : GenericResponseParams
    {
        public List<CharacterRankObj> CharacterRankList { get; set; }
    }
}