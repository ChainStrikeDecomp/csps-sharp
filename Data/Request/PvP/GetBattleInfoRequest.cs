using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetBattleInfoRequest : GenericRequestParams
    {
        public int EndRank { get; set; }
        public int RequestType { get; set; }
    }

    public enum EBATTLE_RANK_REQUEST_TYPE
    {
        NORMAL = 0,
        RESET = 1,
        COMPLETE = 2
    }
}