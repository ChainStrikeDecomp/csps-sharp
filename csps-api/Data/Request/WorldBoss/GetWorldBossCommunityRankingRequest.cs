using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetWorldBossCommunityRankingRequest : GenericRequestParams
    {
        public long UserID { get; set; }
        public int BossID { get; set; }
    }
}