using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CronusInfoResponse : GenericResponseParams
    {
        public bool IsNewSeason { get; set; }
        public CronusSeasonObj CronusSeason { get; set; }
        public CronusRecordObj CronusRecord { get; set; }
        public List<CronusHiddenStageObj> CronusHiddenStageList { get; set; }
        public List<FriendCronusInfoObj> FriendCronusInfoList { get; set; }
        public List<CharacterObj> CharList { get; set; } // technically i think this only needs to be dead chars. but we can send full list.
    }
}