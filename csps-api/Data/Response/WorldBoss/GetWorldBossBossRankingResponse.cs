using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossBossRankingResponse : GenericResponseParams
    {
        public List<WorldBossBossRankingObj> BossList { get; set; }
    }
}