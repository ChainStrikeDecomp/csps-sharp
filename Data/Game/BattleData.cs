using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class BattleData
{
    public int UserID { get; set; }
    public string Nickname { get; set; }
    public int Rank { get; set; }
    public int Score { get; set; }
    public int Level { get; set; }
    public EPvPBattleResultType BattleState { get; set; }
    public string GuildName { get; set; }
    public List<CollectionRangeObj> CharCollectionRangeList { get; set; }
    public List<BattleCharacter> BattleCharInfoList { get; set; }
    public BattleNexus BattleNexusInfo { get; set; }
}

public enum EPvPBattleResultType
{
    NONE = 0,
    FAIL = 1,
    SUCCESS = 2
}

public class BattleCharacter
{
    public CharacterObj Char { get; set; }
    public List<CharacterCostumeObj> CostumeList { get; set; }
    public List<EquipmentInfo> Equipment { get; set; }
    public BattleDeckObj DeckLocation { get; set; }
}

public class BattleNexus
{
    public CombinedNexusInfo Nexus { get; set; }
    public BattleDeckObj DeckLocation { get; set; }
}
