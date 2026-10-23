using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class FriendConnectionInfo
{
    public long SourceId { get; set; }
    public long TargetId { get; set; }
    public long LastSendTime { get; set; }
    public long LastRepTime { get; set; }
}
