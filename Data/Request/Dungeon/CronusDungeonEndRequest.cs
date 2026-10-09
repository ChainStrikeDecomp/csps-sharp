using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CronusDungeonEndRequest : GenericRequestParams
    {
        public long UserId { get; set; }
        public int StageId { get; set; }
        public List<int> CharUidList { get; set; }
        public List<int> DieCharUidList { get; set; }
        public List<int> ClearMissionList { get; set; }
        public List<int> RankMissionList { get; set; }
        public int KillEnemyCount { get; set; }
        public int StageTurnCount { get; set; }
        public string DungeonUniqueKey { get; set; }
    }
}