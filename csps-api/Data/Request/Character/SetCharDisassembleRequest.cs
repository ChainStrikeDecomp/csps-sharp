using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCharDisassembleRequest : GenericRequestParams
    {
        public List<int> MaterialCharUidList { get; set; }
    }
}