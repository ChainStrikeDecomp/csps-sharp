using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetEventSummonResponse : GenericResponseParams
    {
        public int SummonSlot { get; set; }
        public int CharacterID { get; set; }
    }
}