using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CronusClearInfoResponse : GenericResponseParams
    {
        public List<CharacterRankObj> CharacterRankList { get; set; }
        public List<CronusSeasonHiddenObj> CronusSeasonHiddenList { get; set; }
    }
}