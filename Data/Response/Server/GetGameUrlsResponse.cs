using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetGameUrlsResponse : GenericResponseParams
    {
        // authentication (fakehive)
        public string AuthURL { get; set; }
        // promotion (invites, banners, ...anything with Hive account stuff)
        public string PromotionURL { get; set; }
        // gameserver (this will generally match with CDN)
        public string ServiceURL { get; set; }
        // CDN (if using an external service to host bundles)
        public string CdnURL { get; set; }
        // crash reports
        public string ReportURL { get; set; }
        // chat webserver URL (for whisper)
        public string ChatWebURL { get; set; }
    }
}