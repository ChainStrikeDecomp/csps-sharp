using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SellCharacterRequest : GenericRequestParams
    {
        public List<int> CharUidList { get; set; }
    }
}