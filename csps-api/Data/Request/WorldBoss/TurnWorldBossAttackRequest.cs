using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class TurnWorldBossAttackRequest : GenericRequestParams
    {
        public int Season { get; set; }
        public int StageID { get; set; }
        public string DungeonUniqueKey { get; set; }
        public int StageTurnCount { get; set; }
        public long Damage { get; set; }
        public long TurnDamage { get; set; }
    }
}