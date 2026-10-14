using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetDungeonEnterLimitResetRequest : GenericRequestParams
    {
        public int StageID { get; set; }
    }
}