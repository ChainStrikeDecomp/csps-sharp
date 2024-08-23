using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetStageClearListRequest : GenericRequestParams
    {
        public int UserID { get; set; }
        public int StageGrade { get; set; }
    }
}