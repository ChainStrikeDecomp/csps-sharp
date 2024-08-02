using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GmsNoticeFixResponse : GenericResponseParams
    {
        public object GmsNoticeFix { get; set; }
        public object GmsNoticeDisplay { get; set; }
    }
}