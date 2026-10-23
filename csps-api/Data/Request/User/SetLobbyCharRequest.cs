using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetLobbyCharRequest : GenericRequestParams
    {
        public List<int> CharUidList { get; set; }
    }
}