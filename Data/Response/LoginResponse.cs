using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class LoginResponse : GenericResponseParams
    {
        public CombinedUserInfo UserInfo { get; set; }
        public GuildUserInfo GuildUser { get; set; }
        public List<CharacterInfo> CharList { get; set; }
        public List<DungeonLimitInfo> DungeonEnterLimitList { get; set; }
    }
}