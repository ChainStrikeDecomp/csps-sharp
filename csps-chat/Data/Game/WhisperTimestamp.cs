using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Chat.Data;

public class WhisperTimestamp
{
    public List<WhisperTimestampInfo> Info { get; set; }
}

public class WhisperTimestampInfo
{
    public long OtherUserId { get; set; }
    public long MessageCount { get; set; }
    public long ReadTimestamp { get; set; }
    public long LastTimestamp { get; set; }
    public long DelTimestamp { get; set; }
}