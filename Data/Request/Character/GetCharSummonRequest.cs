using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetCharSummonRequest : GenericRequestParams
    {
        public long UserID { get; set; }
        public int SummonId { get; set; }
        public int RewardId { get; set; }
    }
}