using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class TurnWorldBossRequest : GenericRequestParams
    {
        public int StageID { get; set; }
        public string DungeonUniqueKey { get; set; }
        public int StageTurnCount { get; set; }
        public long Damage { get; set; }
        public List<WorldBossDeckObj> DeckInfo { get; set; }
    }
}