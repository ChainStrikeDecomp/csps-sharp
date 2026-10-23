using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class AttendanceRewardResponse : GenericResponseParams
    {
        public bool Popup { get; set; }
        public int Day { get; set; }
    }
}