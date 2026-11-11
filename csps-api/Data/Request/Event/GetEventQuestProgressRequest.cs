using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetEventQuestProgressRequest : GenericRequestParams
    {
        public int EventID { get; set; }
    }
}