using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetChangeCharRangeStatRequest : GenericRequestParams
    {
        public int CharUid { get; set; }
        public int ChangeStatId { get; set; }
    }
}