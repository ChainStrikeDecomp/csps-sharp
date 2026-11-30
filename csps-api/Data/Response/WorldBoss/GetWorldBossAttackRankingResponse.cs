using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossAttackRankingResponse : GenericResponseParams
    {
        public WorldBossAttackRankObj UserRank { get; set; }
        public List<WorldBossAttackPlayerRankObj> RankList { get; set; }
    }
}