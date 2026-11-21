using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class StartWorldBossResponse : GenericResponseParams
    {
        public string DungeonUniqueKey { get; set; }
        public long BossBestDamage { get; set; }
    }
}