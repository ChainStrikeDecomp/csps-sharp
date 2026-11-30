using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetWorldBossClearInfoRequest : GenericRequestParams
    {
        public int BossID { get; set; }
        public int GradeID { get; set; }
    }
}