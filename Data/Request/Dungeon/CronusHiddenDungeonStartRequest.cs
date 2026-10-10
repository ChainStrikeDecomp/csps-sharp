using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CronusHiddenDungeonStartRequest : GenericRequestParams
    {
        public int StageId { get; set; }
        public List<int> CharUidList { get; set; }
    }
}