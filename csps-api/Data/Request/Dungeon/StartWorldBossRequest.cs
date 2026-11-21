using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class StartWorldBossRequest : GenericRequestParams
    {
        public int StageID { get; set; }
        public List<int> CharUidList { get; set; }
    }
}