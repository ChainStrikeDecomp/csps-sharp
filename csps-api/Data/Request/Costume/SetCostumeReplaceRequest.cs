using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCostumeReplaceRequest : GenericRequestParams
    {
        public int CharUid { get; set; }
        public int CostumeUid { get; set; }
    }
}