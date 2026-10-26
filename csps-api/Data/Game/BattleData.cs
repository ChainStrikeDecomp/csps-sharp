using CSPS.Data.DBO;
using CSPS.Manager;
using CSPS.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

    public static async Task<Dictionary<int, BattleData>> FromInfo(List<PvPBattleUserLog> info, AbstractDataProvider provider)
    {
        var index = 0;
        var result = new Dictionary<int, BattleData>();

        foreach(var log in info)
        {
            var characters = await BattleManager.GetBattleLogCharacterList(log.LogID, provider);
            var offense = characters.Where(x => x.UserID == log.OffenseID);
            var defense = characters.Where(x => x.UserID == log.DefenseID);

            var defenseStats = await BattleManager.GetBattleRankUser(log.DefenseID, log.SeasonID, provider);

            var opponent = new BattleData()
            {
                UserID = (int)log.DefenseID,
                Nickname = log.DefenseNickname,
                Rank = defenseStats?.Rank ?? 0,
                Score = log.DefenseScore,
                Level = defenseStats?.Level ?? 0,
                BattleState = log.WinnerID == log.OffenseID ? EPvPBattleResultType.SUCCESS : EPvPBattleResultType.FAIL,
                GuildName = defenseStats?.GuildName ?? string.Empty,
                CharCollectionRangeList = new(),
                BattleCharInfoList = new(),
                BattleNexusInfo = null
            };

            var collection = await CharacterManager.GetCollectionInfo(log.DefenseID, provider);
            var collectionRange = new Dictionary<int, List<int>>();
            foreach (var coll in collection)
            {
                var characterDetail = CSVManager.Characters[coll.ID];
                collectionRange.TryAdd(characterDetail.groupId, new());
                if (!collectionRange[characterDetail.groupId].Contains(characterDetail.baseCharacterId))
                    collectionRange[characterDetail.groupId].Add(characterDetail.baseCharacterId);
            }

            foreach (var group in collectionRange)
            {
                opponent.CharCollectionRangeList.Add(new()
                {
                    CharGroupId = group.Key,
                    CollectionRange = group.Value,
                    UserId = log.DefenseID
                });
            }

            var defenseDeck = await BattleManager.GetDefenseBattleDeck(log.DefenseID, provider);
            if (defenseDeck == null) continue;
            var placements = await BattleManager.GetBattlePlacements(log.DefenseID, defenseDeck.DeckID, provider);

            var nexus = placements.FirstOrDefault(x => x.CharacterType == EPvPCharacterType.NEXUS);
            if (nexus != null)
            {
                var nexusDetail = await NexusManager.GetNexusInfoByUserID(log.DefenseID, provider);
                var nexusInfo = new CombinedNexusInfo(nexusDetail, await NexusManager.GetNexusBuffsByNexusUID(nexusDetail.UID, provider));

                opponent.BattleNexusInfo = new()
                {
                    DeckLocation = BattleDeckObj.FromInfo(nexus),
                    Nexus = nexusInfo
                };
            }

            foreach (var placement in placements.Where(x => x.CharacterType == EPvPCharacterType.CHARACTER))
            {
                var character = await CharacterManager.GetCharacterByID(placement.CharacterID, provider);
                if (character == null) continue;
                var costume = await EquipmentManager.GetCharacterCostume(placement.CharacterID, provider);
                var equipment = await EquipmentManager.GetEquipmentByCharacterID(placement.CharacterID, provider);
                foreach (var equip in equipment)
                {
                    equip.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equip.UID, provider));
                }

                opponent.BattleCharInfoList.Add(new()
                {
                    DeckLocation = BattleDeckObj.FromInfo(placement),
                    Char = RequestExtension.CharacterObjFromCharacterInfo(character),
                    Equipment = equipment,
                    CostumeList = costume != null ? new() { CharacterCostumeObj.FromCostumeInfo(await EquipmentManager.GetCostumeByID(costume.CostumeId, provider)) } : new()
                });
            }

            result[index++] = opponent;
        }

        return result;
    }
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
