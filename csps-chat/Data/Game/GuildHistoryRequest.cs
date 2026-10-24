using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Data;

public class GuildHistoryRequest
{
    public int GuildNum { get; set; }
    public int ShowCount { get; set; }
    public int ShowType { get; set; }
    public string BeginDate { get; set; }
    public long ChannelUserID { get; set; }
    public string LoginKey { get; set; }
}
