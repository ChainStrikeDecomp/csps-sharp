using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class StartEventDungeonResponse : GenericResponseParams
    {
        public DungeonStageObj DungeonStageInfo { get; set; }
    }
}