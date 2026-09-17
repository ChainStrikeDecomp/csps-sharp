using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetChatServerInfoRequest : GenericRequestParams
    {
        public long UserID { get; set; }
    }
}