using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Data.DBO;

public class ChatWhisperMessageContent
{
    public long MessageID { get; set; }
    public long Sender { get; set; }
    public long Receiver { get; set; }
    public long SendTimestamp { get; set; }
    public string Message { get; set; }
}
