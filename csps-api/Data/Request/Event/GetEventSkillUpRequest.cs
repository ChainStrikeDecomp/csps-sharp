using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetEventSkillUpRequest : GenericRequestParams
    {
        public int EventID { get; set; }
        public int DataID { get; set; }
    }
}