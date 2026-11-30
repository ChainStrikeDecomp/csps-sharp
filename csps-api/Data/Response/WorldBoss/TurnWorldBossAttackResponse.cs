using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class TurnWorldBossAttackResponse : GenericResponseParams
    {
        public long MaxHP { get; set; }
        public long FromDamage { get; set; }
        public string LastNickname { get; set; }
    }
}