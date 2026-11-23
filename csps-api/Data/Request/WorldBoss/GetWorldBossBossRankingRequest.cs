using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetWorldBossBossRankingRequest : GenericRequestParams
    {
        public int UserID { get; set; }
        public int BossID { get; set; }
    }
}