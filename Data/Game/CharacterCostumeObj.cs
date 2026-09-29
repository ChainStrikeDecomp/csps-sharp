using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CharacterCostumeObj
{
    public int Uid { get; set; }
    public int Id { get; set; }
    public int StatType { get; set; }
    public int UseCharUid { get; set; }
    public int ChangeCnt { get; set; }
    public int IsVisible { get; set; }
    public int IsLock { get; set; }
    public long InsertTime { get; set; }

    public static List<CharacterCostumeObj> FromCostumeInfo(List<CostumeInfo> costumes)
    {
        return [.. costumes.Select(FromCostumeInfo)];
    }

    public static CharacterCostumeObj FromCostumeInfo(CostumeInfo costume)
    {
        return new()
        {
            Uid = costume.UID,
            Id = costume.ID,
            StatType = costume.StatType,
            UseCharUid = costume.EquippedCharacterID,
            ChangeCnt = costume.ChangeCount,
            IsVisible = costume.Visible,
            IsLock = costume.Locked ? 1 : 0,
            InsertTime = costume.InsertTime
        };
    }
}
