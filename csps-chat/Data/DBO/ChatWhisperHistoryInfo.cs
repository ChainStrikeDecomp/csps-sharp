using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Data.DBO;

public class ChatWhisperHistoryInfo
{
    public long Sender { get; set; }
    public long Receiver { get; set; }
    public long LastReadTimestamp { get; set; }
    public long LastSendTimestamp { get; set; }
    public int MessageCount { get; set; }
}
