using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GmsNoticeFixResponse : GenericResponseParams
    {
        public GmsNoticeFixObj GmsNoticeFix { get; set; } = new();
        public GmsNoticeDisplayObj GmsNoticeDisplay { get; set; } = new();
    }
}