using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCostumeVisibleRequest : GenericRequestParams
    {
        public int CostumeUid { get; set; }
        public int VisibleType { get; set; }
    }
}