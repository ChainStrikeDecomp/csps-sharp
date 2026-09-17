using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetMailBoxItemRewardResponse : GenericResponseParams
    {
        public List<MailBoxObj> MailBoxList { get; set; }
        public List<UserBoosterObj> BoosterList { get; set; }
        public List<RewardItem> RewardItemList { get; set; }
        public int TotalCharSlotCnt { get; set; }
    }
}