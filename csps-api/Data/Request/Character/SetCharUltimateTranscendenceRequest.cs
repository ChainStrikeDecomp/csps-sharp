using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCharUltimateTranscendenceRequest : GenericRequestParams
    {
        public int CharUID { get; set; }
        public List<int> UseCharUidList { get; set; }
    }
}