using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCharTranscendenceRequest : GenericRequestParams
    {
        public int CharUid { get; set; }
        public List<int> UseCharUidList { get; set; }
    }
}