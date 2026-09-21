using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetCharAwakenResponse : GenericResponseParams
    {
        public CharacterObj Char { get; set; }
        public CombinedUserInfo UserInfo { get; set; }
    }
}