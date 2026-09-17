using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetUserInfoResponse : GenericResponseParams
    {
        public CombinedUserInfo UserInfo { get; set; }
        public int Representative { get; set; }
        public int BattleScore { get; set; }
        public string GuildName { get; set; }
    }
}