using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetWorldBossAttackRankingRequest : GenericRequestParams
    {
        public int Season { get; set; }
        public int RankingType { get; set; }
    }
}