using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetDayDungeonInfoResponse : GenericResponseParams
    {
        public DailyDungeonMissionObj DaydungeonDailyMissionObj { get; set; }
    }
}