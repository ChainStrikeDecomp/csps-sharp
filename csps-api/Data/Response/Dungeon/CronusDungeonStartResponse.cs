using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CronusDungeonStartResponse : GenericResponseParams
    {
        public DungeonStageObj DungeonStageInfo { get; set; }
    }
}