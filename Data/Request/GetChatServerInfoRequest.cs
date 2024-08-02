using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetChatServerInfoRequest : GenericRequestParams
    {
        public int UserID { get; set; }
    }
}