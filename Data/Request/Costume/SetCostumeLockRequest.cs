using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCostumeLockRequest : GenericRequestParams
    {
        public int CostumeUid { get; set; }
    }
}