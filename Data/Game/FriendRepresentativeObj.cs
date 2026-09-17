using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class FriendRepresentativeObj
{
    public long UserId { get; set; }
    public string Nickname { get; set; }
    public int State { get; set; }
    public CharacterInfo Char { get; set; }
    public CharacterEquipmentInfo CharEquipment { get; set; }
    public List<CharacterCostumeInfo> CostumeList { get; set; }
    public List<EquipmentInfo> EquipmentList { get; set; }
}
