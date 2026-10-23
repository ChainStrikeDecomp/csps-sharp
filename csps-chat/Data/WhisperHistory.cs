using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Chat.Data;

public class WhisperHistory
{
    public List<WhisperInfo> Info { get; set; }
}

public class WhisperInfo
{
    public long OtherUserId { get; set; }
    public long MessageCount { get; set; }
    public long ReadTimestamp { get; set; }
    public long LastTimestamp { get; set; }
    public long DelTimestamp { get; set; }
}