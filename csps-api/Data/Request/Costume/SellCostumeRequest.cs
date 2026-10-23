using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SellCostumeRequest : GenericRequestParams
    {
        public List<int> CostumeUidList { get; set; }
    }
}