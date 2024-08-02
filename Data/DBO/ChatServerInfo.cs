namespace CSPS.Data.DBO
{
    public class ChatServerInfo
    {
        public string ServerName { get; set; }
        public string ChatServerURL { get; set; }
        public string ChatServerIP { get; set; }
        public string ChatServerPort { get; set; }
    }

    public class ChatServerAccessInfo
    {
        public int Result { get; set; } = 100;
        public string ChatServerURL { get; set; }
        public string ChatServerIP { get; set; }
        public string ChatServerPort { get; set; }
        public int GameServerID { get; set; } = 1019;
        public string GameServerName { get; set; } = "chainstrike";
        public string LoginKey { get; set; }

        public static ChatServerAccessInfo FromServerInfo(ChatServerInfo info, string loginKey)
        {
            return new()
            {
                ChatServerURL = info.ChatServerURL,
                ChatServerIP = info.ChatServerIP,
                ChatServerPort = info.ChatServerPort,
                LoginKey = loginKey
            };
        }
    }
}