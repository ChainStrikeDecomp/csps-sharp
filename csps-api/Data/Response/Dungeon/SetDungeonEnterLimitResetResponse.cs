using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetDungeonEnterLimitResetResponse : GenericResponseParams
    {
        public DungeonEnterLimitLogObj DungeonEnterLimitLogObj { get; set; }
    }
}