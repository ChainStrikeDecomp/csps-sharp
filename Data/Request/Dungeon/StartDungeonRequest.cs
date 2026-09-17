using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class StartDungeonRequest : GenericRequestParams
    {
        public long UserId { get; set; }
        public int StageId { get; set; }
        public long FriendUserId { get; set; }
        public int FriendCharUid { get; set; }
        public List<int> CharUidList { get; set; }
    }
}