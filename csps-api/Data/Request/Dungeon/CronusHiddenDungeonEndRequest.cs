using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CronusHiddenDungeonEndRequest : GenericRequestParams
    {
        public long UserId { get; set; }
        public int StageId { get; set; }
        public List<int> CharUidList { get; set; }
        public List<int> DieCharUidList { get; set; }
        public int KillEnemyCount { get; set; }
        public int StageTurnCount { get; set; }
        public int Wave { get; set; }
        public string DungeonUniqueKey { get; set; }
    }
}