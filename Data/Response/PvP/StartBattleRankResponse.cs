using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class StartBattleRankResponse : GenericResponseParams
    {
        public Dictionary<int, List<EquipmentInfo>> DefenseCharEquipmentList { get; set; }
    }
}