using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCharEnchantRequest : GenericRequestParams
    {
        public int Uid { get; set; }
        public List<int> UseCharUidList { get; set; }
    }
}