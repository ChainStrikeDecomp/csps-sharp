using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class StartBattleRankRequest : GenericRequestParams
    {
        public long DefenseID { get; set; }
        public List<int> CharUidList { get; set; }
        public List<int> DefenseCharUidList { get; set; }
    }
}