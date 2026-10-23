using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class FriendListResponse : GenericResponseParams
    {
        public int FriendRequestReceiveCount { get; set; }
        public List<FriendObj> FriendList { get; set; }
    }
}