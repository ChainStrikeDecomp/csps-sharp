using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetEventCraftingRollRequest : GenericRequestParams
    {
        public int EventID { get; set; }
        public int DataID { get; set; }
        public int SetID { get; set; }
        public int MainStatID { get; set; }
        public int SlotID { get; set; }

        public List<int> LockedStats { get; set; }
    }
}