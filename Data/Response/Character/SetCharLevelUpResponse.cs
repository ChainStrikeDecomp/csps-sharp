using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetCharLevelUpResponse : GenericResponseParams
    {
        public CharacterInfo Char { get; set; }
    }
}