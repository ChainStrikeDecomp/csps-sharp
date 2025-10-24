using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO
{
    public class GmsNoticeDisplayObj
    {
        public string Color { get; set; } = string.Empty;
        public long EndDate { get; set; } = 0;
        [JsonProperty(PropertyName = "acquireType")]
        public int AcquireType { get; set; } = 0;
        public int Market { get; set; } = 0;
        public int RepeatType { get; set; } = 0;
        public long StartDate { get; set; } = 0;
        public int Status { get; set; } = 0;
        public string Message { get; set; } = string.Empty;
    }
}
