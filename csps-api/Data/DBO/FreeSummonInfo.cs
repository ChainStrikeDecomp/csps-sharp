using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class FreeSummonInfo
{
    public long UserID { get; set; }
    public int SummonId { get; set; }
    public long NextFreeSummonTime { get; set; }
}
