using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class DungeonContinueRequest : GenericRequestParams
    {
        public int DungeonStageID { get; set; }
        public string DungeonUniqueKey { get; set; }
    }
}