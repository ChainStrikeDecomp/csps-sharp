using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class EndDungeonRequest : GenericRequestParams
    {
        public long UserId { get; set; }
        public int StageId { get; set; }
        public List<int> ClearMissionList { get; set; }
        public List<int> RankMissionList { get; set; }
        public int KillEnemyCount { get; set; }
        public int StageTurnCount { get; set; }
        public int WaveClearCount { get; set; }
        public string DungeonUniqueKey { get; set; }
        public List<QuestAchievementInfo> QuestAchievementList { get; set; }
        public List<int> CharUidList { get; set; }
        public long FriendUserId { get; set; }
        public int FriendCharUid { get; set; }
    }
}