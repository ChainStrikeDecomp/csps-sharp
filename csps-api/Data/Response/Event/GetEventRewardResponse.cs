using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetEventRewardResponse : GenericResponseParams
    {
        public List<RewardItem> RewardItemObjList { get; set; }
    }
}