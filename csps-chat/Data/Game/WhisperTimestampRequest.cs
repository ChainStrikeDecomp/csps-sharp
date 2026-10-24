using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Data;

public class WhisperTimestampRequest
{
    public string GameServerName { get; set; }
    public long ChannelUserID { get; set; }
    public string LoginKey { get; set; }
}
