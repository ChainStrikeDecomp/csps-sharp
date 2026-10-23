using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetItemMakingRequest : GenericRequestParams
    {
        public int MakingItemId { get; set; }
        public int Count { get; set; }
    }
}