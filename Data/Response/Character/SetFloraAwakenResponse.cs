using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetFloraAwakenResponse : GenericResponseParams
    {
        public List<CharacterObj> CharArray { get; set; }
        public CombinedUserInfo UserInfo { get; set; }
    }
}