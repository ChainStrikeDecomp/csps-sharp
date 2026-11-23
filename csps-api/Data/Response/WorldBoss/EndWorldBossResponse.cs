using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class EndWorldBossResponse : GenericResponseParams
    {
        public DungeonEnterLimitLogObj DungeonEnterLimitLogObj { get; set; }
        public List<RewardItem> RewardItemList { get; set; }
        public List<WorldBossDamageRankObj> DamageRank { get; set; }
        public int OpenDay { get; set; }
        public long SeasonDamage { get; set; }
    }
}