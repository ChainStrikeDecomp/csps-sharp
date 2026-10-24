using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Chat.Data;

public class WhisperHistory
{
    public List<WhisperInfo> Info { get; set; }
}

public class WhisperInfo
{
    public List<WhisperEntry> MessageList { get; set; }
}

public class WhisperEntry
{
    public int Type { get; set; }
    public long Timestamp { get; set; }
    public string ChatMsg { get; set; } // this is a ChatMessage type, but serialized and base64-encoded.
}