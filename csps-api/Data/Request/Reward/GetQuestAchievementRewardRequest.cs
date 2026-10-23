using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetQuestAchievementRewardRequest : GenericRequestParams
    {
        public int QuestAchievementId { get; set; }
    }
}