using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossMainResponse : GenericResponseParams
    {
        public WorldBossSeasonObj SeasonInfo { get; set; }
        public WorldBossRecordObj MyInfo { get; set; }
        public int RankID { get; set; }
        public WorldBossResultObj SeasonResult { get; set; }
    }
}