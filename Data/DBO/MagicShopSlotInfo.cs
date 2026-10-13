using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class MagicShopSlotInfo
{
    public long UserID { get; set; }
    public int SlotNumber { get; set; }
    public int RewardType { get; set; }
    public int RewardID { get; set; }
    public int RewardValue { get; set; }
    public bool Purchased { get; set; }
}

public class MagicShopEquipmentInfo
{
    public long UserID { get; set; }
    public int SlotNumber { get; set; }
    public int PropertySlot { get; set; }
    public int OptType { get; set; }
    public int OptValue { get; set; }
}
