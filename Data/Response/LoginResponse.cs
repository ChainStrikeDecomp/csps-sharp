using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class LoginResponse : GenericResponseParams
    {
        public CombinedUserInfo UserInfo { get; set; }
        public GuildUserInfo GuildUser { get; set; }
    }
}