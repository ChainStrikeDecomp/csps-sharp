using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class StartWorldBossAttackResponse : GenericResponseParams
    {
        public string DungeonUniqueKey { get; set; }
        public long BestDamage { get; set; }
    }
}