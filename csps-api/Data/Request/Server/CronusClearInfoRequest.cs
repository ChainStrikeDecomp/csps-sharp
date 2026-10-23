using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CronusClearInfoRequest : GenericRequestParams
    {
        public int StageID { get; set; }
    }
}