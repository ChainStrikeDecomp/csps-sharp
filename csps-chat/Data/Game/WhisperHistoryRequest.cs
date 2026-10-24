using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Data;

public class WhisperHistoryRequest
{
    public string GameServerName { get; set; }
    public long ChannelUserID { get; set; }
    public string LoginKey { get; set; }
    public List<ChatWhisperUser> OtherUserIdList { get; set; }
}

public class ChatWhisperUser
{
    public long OtherUserID { get; set; }
    public int ShowType { get; set; }
    public long BeginTimestamp { get; set; }
    public int ShowCount { get; set; }
}