using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetEventQuestProgressResponse : GenericResponseParams
    {
        public List<EventProgressInfo> EventProgress { get; set; }
        public List<EventQuestInfo> QuestProgressList { get; set; }
        public List<EventClaimInfo> EventRewardList { get; set; }
        public List<EventExtraDataInfo> EventExtraData { get; set; }
    }
}