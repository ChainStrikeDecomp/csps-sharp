using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class BattleDefenseLogObj
{
    public int Idx { get; set; }
    public int OffenseId { get; set; }
    public string OffenseNickname { get; set; }
    public List<int> OffenseCharList { get; set; }
    public List<int> OffenseCharLevel { get; set; }
    public List<int> OffenseCostumeList { get; set; }
    public int OffenseScore { get; set; }
    public int DefenseId { get; set; }
    public string DefenseNickname { get; set; }
    public List<int> DefenseCharList { get; set; }
    public List<int> DefenseCharLevel { get; set; }
    public List<int> DefenseCostumeList { get; set; }
    public int DefenseScore { get; set; }
    public int WinnerID { get; set; }
    public int DefenseHonorPoint { get; set; }

    public static BattleDefenseLogObj FromInfo(PvPBattleUserLog info, List<PvPBattleLogCharacter> offense, List<PvPBattleLogCharacter> defense)
    {
        return new()
        {
            Idx = info.LogID,
            OffenseId = (int)info.OffenseID,
            OffenseNickname = info.OffenseNickname,
            OffenseCharList = offense.OrderBy(x => x.CharacterSlot).Select(x => x.CharacterID).ToList(),
            OffenseCharLevel = offense.OrderBy(x => x.CharacterSlot).Select(x => x.Level).ToList(),
            OffenseCostumeList = offense.OrderBy(x => x.CharacterSlot).Select(x => x.Costume).ToList(),
            OffenseScore = info.OffenseScore,
            DefenseId = (int)info.DefenseID,
            DefenseNickname = info.DefenseNickname,
            DefenseCharList = defense.OrderBy(x => x.CharacterSlot).Select(x => x.CharacterID).ToList(),
            DefenseCharLevel = defense.OrderBy(x => x.CharacterSlot).Select(x => x.Level).ToList(),
            DefenseCostumeList = defense.OrderBy(x => x.CharacterSlot).Select(x => x.Costume).ToList(),
            DefenseScore = info.DefenseScore,
            WinnerID = (int)info.WinnerID,
            DefenseHonorPoint = info.RevengePoints
        };
    }

    public static List<BattleDefenseLogObj> FromInfo(List<PvPBattleUserLog> info, List<PvPBattleLogCharacter> offense, List<PvPBattleLogCharacter> defense)
    {
        return info.Select(x => FromInfo(x, offense.Where(y => y.LogID == x.LogID).ToList(), defense.Where(y => y.LogID == x.LogID).ToList())).ToList();
    }
}
