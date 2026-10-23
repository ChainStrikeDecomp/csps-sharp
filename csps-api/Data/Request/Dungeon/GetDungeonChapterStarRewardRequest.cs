using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetDungeonChapterStarRewardRequest : GenericRequestParams
    {
        public int ChapterId { get; set; }
        public int ClearRankCount { get; set; }
    }
}