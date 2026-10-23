using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetFloraAwakenRequest : GenericRequestParams
    {
        public List<int> UidArray { get; set; }
    }
}