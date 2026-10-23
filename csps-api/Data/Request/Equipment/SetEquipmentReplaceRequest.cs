using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetEquipmentReplaceRequest : GenericRequestParams
    {
        public int CharUid { get; set; }
        public int ReplaceEquipmentUid { get; set; }
        public int InstalledEquipmentUid { get; set; }
    }
}