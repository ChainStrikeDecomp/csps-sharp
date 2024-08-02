using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetStageClearListRequest : GenericRequestParams
    {
        public int UserID { get; set; } = 0;
        public int StageGrade { get; set; } = 0;
    }
}