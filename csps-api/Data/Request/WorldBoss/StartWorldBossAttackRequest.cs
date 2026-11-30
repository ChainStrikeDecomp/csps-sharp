using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class StartWorldBossAttackRequest : GenericRequestParams
    {
        public int Season { get; set; }
        public int StageID { get; set; }
        public List<int> CharUidList { get; set; }
    }
}