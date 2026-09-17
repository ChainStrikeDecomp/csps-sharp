using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class FriendAddListResponse : GenericResponseParams
    {
        public List<FriendObj> SendFriendList { get; set; }
        public List<FriendObj> RecommendFriendList { get; set; }
    }
}