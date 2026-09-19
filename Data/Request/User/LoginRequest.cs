using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Request
{
    public class LoginRequest : GenericRequestParams
    {
        public long PlayerID { get; set; }
        public string AccessToken { get; set; }

        public string Channel { get; set; }
        public string ChannelID { get; set; }
        public long ChannelDID { get; set; }
        public string HubPicture { get; set; }
        public string Country { get; set; }

        public int NetworkType { get; set; }
        public string DeviceModel { get; set; }
        public string OSVersion { get; set; }
        public string GameIndex { get; set; }
        public string AppVersion { get; set; }
        public string PatchVersion { get; set; }
        public string ServerVersion { get; set; }
        public string DeviceLanguage { get; set; }
        public string GameLanguage { get; set; }

        public int IsEmulator { get; set; }
        public int IsRepackaged { get; set; }
        public string Funnels { get; set; }
    }
}