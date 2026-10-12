using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Data;

public class ChatMessage
{
    public CHAT_TYPE ChatType { get; set; }
    public string Message { get; set; } = string.Empty;
    public int LangCode { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public long WhisperID { get; set; }
}
