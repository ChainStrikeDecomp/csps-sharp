using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Chat.Data;

public class GuildHistory
{
    public List<MessageHistory> MessageList { get; set; }
}

public class MessageHistory
{
    public string Date { get; set; }
    public string ChatMessage { get; set; }
}