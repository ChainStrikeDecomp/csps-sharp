using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetSpecialAttendanceRewardRequest : GenericRequestParams
    {
        public int TypeId { get; set; }
        public int Day { get; set; }
    }
}