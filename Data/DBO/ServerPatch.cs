namespace CSPS.Data.DBO
{
    public class ServerPatch
    {
        public int id { get; set; }
        public string patch_version { get; set; }
        public string cdn_url { get; set; }
    }
}