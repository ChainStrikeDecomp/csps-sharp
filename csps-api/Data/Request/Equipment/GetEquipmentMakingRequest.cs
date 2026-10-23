using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetEquipmentMakingRequest : GenericRequestParams
    {
        public int MakingRelicId { get; set; }
    }
}