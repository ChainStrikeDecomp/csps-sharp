using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossCommunityRankingResponse : GenericResponseParams
    {
        public WorldBossSeasonSummaryObj SeasonInfo { get; set; }
        public List<WorldBossBossRankingObj> BossList { get; set; }
    }
}