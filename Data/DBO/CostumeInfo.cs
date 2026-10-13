using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CostumeInfo
{
    public long OwnerID { get; set; }
    public int UID { get; set; }
    public int ID { get; set; }
    public int StatType { get; set; }
    public int EquippedCharacterID { get; set; }
    public int ChangeCount { get; set; }
    public int Visible { get; set; }
    public bool Locked { get; set; }
    public long InsertTime { get; set; }
}
