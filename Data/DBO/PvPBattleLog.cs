using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class PvPBattleLog
{
    public int LogID { get; set; }
    public int SeasonID { get; set; }
    public long OffenseID { get; set; }
    public long DefenseID { get; set; }
    public int OffenseScore { get; set; }
    public int DefenseScore { get; set; }
    public long WinnerID { get; set; }
    public int RevengePoints { get; set; }
}

public class PvPBattleUserLog
{
    public int LogID { get; set; }
    public int SeasonID { get; set; }
    public long OffenseID { get; set; }
    public long DefenseID { get; set; }
    public int OffenseScore { get; set; }
    public int DefenseScore { get; set; }
    public long WinnerID { get; set; }
    public int RevengePoints { get; set; }
    public string OffenseNickname { get; set; }
    public string DefenseNickname { get; set; }
}

public class PvPBattleLogCharacter
{
    public int LogID { get; set; }
    public long UserID { get; set; }
    public int CharacterSlot { get; set; }
    public int CharacterID { get; set; }
    public int Level { get; set; }
    public int Costume { get; set; }
}
