using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCharLevelUpRequest : GenericRequestParams
    {
        public int Uid { get; set; }
        public List<int> ItemList { get; set; }
    }
}