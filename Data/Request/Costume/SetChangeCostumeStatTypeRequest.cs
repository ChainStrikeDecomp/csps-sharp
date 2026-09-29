using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetChangeCostumeStatTypeRequest : GenericRequestParams
    {
        public int CostumeUid { get; set; }
        public int ChangeStatType { get; set; }
    }
}