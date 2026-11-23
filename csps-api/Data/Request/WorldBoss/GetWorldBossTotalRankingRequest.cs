using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetWorldBossTotalRankingRequest : GenericRequestParams
    {
        public long UserID { get; set; }
    }
}