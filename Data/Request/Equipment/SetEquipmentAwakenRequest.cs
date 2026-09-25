using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetEquipmentAwakenRequest : GenericRequestParams
    {
        public int EquipmentUid { get; set; }
    }
}