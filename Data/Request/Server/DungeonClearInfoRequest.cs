using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class DungeonClearInfoRequest : GenericRequestParams
    {
        public int StageID { get; set; }
    }
}