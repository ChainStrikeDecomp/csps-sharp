using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossAttackHpResponse : GenericResponseParams
    {
        public long MaxHp { get; set; }
        public long FromDamage { get; set; }
    }
}