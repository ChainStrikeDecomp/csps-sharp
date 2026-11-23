using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossUserRecordResponse : GenericResponseParams
    {
        public List<WorldBossSeasonUsageObj> CurrentSeason { get; set; }
        public List<WorldBossSeasonUsageObj> BestSeason { get; set; }
    }
}