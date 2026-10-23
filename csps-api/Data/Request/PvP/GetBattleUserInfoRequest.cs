using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetBattleUserInfoRequest : GenericRequestParams
    {
        public int BattleUserID { get; set; }
    }
}