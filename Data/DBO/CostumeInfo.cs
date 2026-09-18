using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CostumeInfo
{
    public int UID { get; set; }
    public int ID { get; set; }
    public int StatType { get; set; }
    public int UseCharUid { get; set; }
    public int ChangeCount { get; set; }
    public bool Visible { get; set; }
    public bool Locked { get; set; }
    public long InsertTime { get; set; }
}
