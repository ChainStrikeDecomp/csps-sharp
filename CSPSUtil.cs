namespace CSPS
{
    public class CSPSUtil
    {
        public static ChainStrike.RequestType RequestTypeFromString(string api)
        {
            return api switch
            {
                "CheckPatch" => ChainStrike.RequestType.CheckPatch,
                "Login" => ChainStrike.RequestType.Login,
                _ => ChainStrike.RequestType.NoneType
            };
        }
    }
}