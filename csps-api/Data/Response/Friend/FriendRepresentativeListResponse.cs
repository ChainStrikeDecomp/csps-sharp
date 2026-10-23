using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class FriendRepresentativeListResponse : GenericResponseParams
    {
        public List<FriendRepresentativeObj> FriendRepresentativeList { get; set; }
    }
}