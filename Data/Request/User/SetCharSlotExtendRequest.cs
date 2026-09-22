using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetCharSlotExtendRequest : GenericRequestParams
    {
        public int GoodsType { get; set; }
        public int NumExtend { get; set; }
    }
}