using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetDailyQuestRewardRequest : GenericRequestParams
    {
        public int DailyQuestId { get; set; }
    }
}