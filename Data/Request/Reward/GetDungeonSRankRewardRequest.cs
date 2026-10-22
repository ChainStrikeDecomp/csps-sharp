using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetDungeonSRankRewardRequest : GenericRequestParams
    {
        public int Mode { get; set; }
    }
}