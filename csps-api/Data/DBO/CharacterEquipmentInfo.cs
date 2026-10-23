using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CharacterEquipmentInfo
{
    public int CharacterId { get; set; }
    public int EquipmentId { get; set; }
    public int Slot { get; set; }
}
