using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Data;

public class ChatNotify
{
    public string Message { get; set; }
    public CHAT_TYPE ChatType { get; set; }
    public int LangCode { get; set; }
    public string Nickname { get; set; }
    [JsonProperty("userId")]
    public long UserID { get; set; }
    [JsonProperty("acquireType")]
    public CHAT_ACQUIRE_TYPE AcquireType { get; set; }
}
