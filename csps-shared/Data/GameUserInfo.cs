using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data;

public class GameUserInfo
{
    public long HiveID { get; set; }
    public long UserID { get; set; }
    public string Nickname { get; set; }
    public int Exp { get; set; }
    public int Level { get; set; }
    public long LastLoginTime { get; set; }
    public int ActingCnt { get; set; }
    public int WorldBossMaxPoint { get; set; }
    public int CharSlotCnt { get; set; }
    public int EquipmentSlotCnt { get; set; }
    public int RelicSlotCnt { get; set; }
    public int CostumeSlotCnt { get; set; }
    public int Representative { get; set; }
    public int RepresentativeId { get; set; }
    public int RepresentativeCostumeId { get; set; }
    public bool AwakenDungeonOpen { get; set; }
}