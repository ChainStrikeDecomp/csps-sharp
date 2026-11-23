using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossTotalRankingResponse : GenericResponseParams
    {
        public WorldBossSeasonkRankObj2 MyInfo { get; set; }
        public List<WorldBossSeasonRankUserInfo> RankList { get; set; }
    }
}