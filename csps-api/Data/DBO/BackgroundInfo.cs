using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class BackgroundInfo
{
    public long OwnerId { get; set; }
    public int UID { get; set; }
    public int ID { get; set; }
    public bool InUse { get; set; }
    public long InsertTime { get; set; }
}
