using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetEquipmentMakingResponse : GenericResponseParams
    {
        public RewardItem RewardItemObj { get; set; }
        public List<RewardItem.Object> UseItemList { get; set; }
    }
}