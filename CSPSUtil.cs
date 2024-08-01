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
                "GetAuthServer" => ChainStrike.RequestType.GetAuthServer,
                _ => ChainStrike.RequestType.NoneType
            };
        }
    }
}