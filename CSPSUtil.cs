namespace CSPS
{
    public class CSPSUtil
    {
        public static ChainStrike.RequestType RequestTypeFromString(string api)
        {
            return api switch
            {
                "CheckPatch" => ChainStrike.RequestType.CheckPatch,
                _ => ChainStrike.RequestType.NoneType
            };
        }
    }
}