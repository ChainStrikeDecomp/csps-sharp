using CSPS.Chat.Data;
using CSPS.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Handler;

public class GuildChatHandler
{
    public static async Task<GuildHistory> GetChatHistory(GuildHistoryRequest request, ChatToken token)
    {
        return new() { MessageList = new() };
    }
}
