using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.Game;

public class EquipmentObj
{
    public long OwnerID { get; set; }
    public int UID { get; set; }
    public int ID { get; set; }
    public int Type { get; set; }
    public int Grade { get; set; }
    public int UseCharUID { get; set; } = 0;
    public int Level { get; set; } = 0;
    public int MainOptType { get; set; }
    public int MainOptValue { get; set; }
    public int PrefixOptType { get; set; }
    public int PrefixOptValue { get; set; }
    public int Locked { get; set; } = 0;
    public int EnchantCorrection { get; set; } = 0;
    public int GetApiCode { get; set; } = 1;
    public long InsertTime { get; set; }
    public List<int> SubOptTypeList { get; set; }
    public List<int> SubOptValueList { get; set; }
}