using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetEquipmentDisassembleResponse : GenericResponseParams
    {
        public List<RewardItem.Object> RewardItem { get; set; }
        public List<EquipmentInfo> EquipmentList { get; set; }
    }
}