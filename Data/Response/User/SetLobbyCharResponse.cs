using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetLobbyCharResponse : GenericResponseParams
    {
        public List<int> LobbyCharUidList { get; set; }
    }
}