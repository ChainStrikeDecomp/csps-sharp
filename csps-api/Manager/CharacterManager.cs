using CSPS.Chat;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Shared;

namespace CSPS.Manager
{
    public class CharacterManager
    {
        public static async Task<int> CreateCharacter(long playerID, int characterID, AbstractDataProvider provider)
        {
            // create a new character for the provider player/character combination
            var characterData = CSVManager.Characters[characterID];
            var timestamp = CSPSUtil.GetTimestamp();
            var character = new CharacterInfo
            {
                OwnerID = playerID, ID = characterID, InsertTime = timestamp
            };

            var result = await provider.Insert("characters", character, new[] { "uid", "battle_deck", "guild_battle_deck" });

            var collectionList = await GetCollectionInfo(playerID, provider);
            if (!collectionList.Any(x => x.ID == characterData.baseCharacterId))
                await provider.Insert("character_collection", new CharacterCollectionInfo() { UserID = playerID, ID = characterData.baseCharacterId });

            if (characterData.currentGrade >= 5)
            {
                await CSPSUtil.MakeAcquire(playerID, CHAT_ACQUIRE_TYPE.CharSummon, RequestExtension.CharacterObjFromCharacterInfo(result));
            }

            return result.UID;
        }

        public static async Task SetLobbyCharNum(long playerID, int characterUID, int lobbyNumber, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE characters SET lobby_assignment = 0 WHERE lobby_assignment = {provider.Parameter} AND owner_id = {provider.Parameter}", lobbyNumber, playerID);
            await provider.ExecuteQueryNoResult($"UPDATE characters SET lobby_assignment = {provider.Parameter} WHERE uid = {provider.Parameter} AND owner_id = {provider.Parameter}", lobbyNumber, characterUID, playerID);
        }

        public static async Task RemoveLobbyCharacters(long playerID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE characters SET lobby_assignment = 0 WHERE owner_id = {provider.Parameter}", playerID);
        }

        public static async Task<List<CharacterInfo>> GetCharacters(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<CharacterInfo>($@"
SELECT characters.*, 
CASE
    WHEN battle_deck_placements.deck_id IS NOT NULL
    THEN 1
    ELSE 0
END AS battle_deck,
0 AS guild_battle_deck
FROM characters 
LEFT JOIN (
    SELECT battle_deck_placements.* FROM battle_deck_placements
    INNER JOIN battle_decks ON battle_decks.deck_id = battle_deck_placements.deck_id
    WHERE battle_decks.deck_type = {(int)BattleDeckType.PVP_DEFENSE}
) battle_deck_placements
ON characters.uid = battle_deck_placements.character_id
WHERE owner_id = {provider.Parameter}", userID);
        }

        public static async Task RemoveCharacter(long userID, long characterID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM characters WHERE owner_id = {provider.Parameter} AND uid = {provider.Parameter}", userID, characterID);
        }

        public static async Task<CharacterInfo?> GetCharacterByID(int characterID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<CharacterInfo>($@"
SELECT characters.*, 
CASE
    WHEN battle_deck_placements.deck_id IS NOT NULL
    THEN 1
    ELSE 0
END AS battle_deck,
0 AS guild_battle_deck
FROM characters 
LEFT JOIN (
    SELECT battle_deck_placements.* FROM battle_deck_placements
    INNER JOIN battle_decks ON battle_decks.deck_id = battle_deck_placements.deck_id
    WHERE battle_decks.deck_type = {(int)BattleDeckType.PVP_DEFENSE}
) battle_deck_placements
ON characters.uid = battle_deck_placements.character_id
WHERE uid = {provider.Parameter}", characterID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task SetCharacterExperience(int characterID, int level, int experience, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE characters SET level = {provider.Parameter}, experience = {provider.Parameter} WHERE uid = {provider.Parameter}", level, experience, characterID);
        }

        public static async Task SetCharacterPowerUpExperience(int characterID, int level, int experience, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE characters SET enchant_level = {provider.Parameter}, enchant_experience = {provider.Parameter} WHERE uid = {provider.Parameter}", level, experience, characterID);
        }

        public static async Task SetCharacterStatType(int characterID, int stat, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE characters SET stat_type = {provider.Parameter} WHERE uid = {provider.Parameter}", stat, characterID);
        }

        public static async Task SetCharacterLockStatus(int characterID, bool locked, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE characters SET locked = {provider.Parameter} WHERE uid = {provider.Parameter}", locked, characterID);
        }

        public static async Task IncreaseSkillLevel(int characterID, int skillIndex, AbstractDataProvider provider)
        {
            var targetSkill = $"skill_{skillIndex+1}_level";
            await provider.ExecuteQueryNoResult($"UPDATE characters SET {targetSkill} = {targetSkill} + 1 WHERE uid = {provider.Parameter}", characterID);
        }

        public static async Task SetCharacterEvolved(int characterID, int newTableID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($@"
                UPDATE characters 
                SET id = {provider.Parameter}, level = 1, experience = 0,
                enchant_level = 0, enchant_experience = 0
                WHERE uid = {provider.Parameter}
            ", newTableID, characterID);
        }

        public static async Task SetCharacterAwakened(int characterID, int newTableID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($@"
                UPDATE characters 
                SET id = {provider.Parameter}
                WHERE uid = {provider.Parameter}
            ", newTableID, characterID);
        }

        public static async Task AddCharacterUltimateTranscendence(int characterID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($@"
                UPDATE characters 
                SET transcendence_level = transcendence_level + 1
                WHERE uid = {provider.Parameter}
            ", characterID);
        }

        public static async Task<List<CharacterEquipmentInfo>> GetCharacterEquipment(int characterID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment WHERE character_id = {provider.Parameter}", characterID);
        }

        public static async Task<List<CharacterEquipmentObj>> GetCharacterEquipmentByUserID(long userID, AbstractDataProvider provider)
        {
            var result = new List<CharacterEquipmentObj>();
            var equipmentList = await provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment INNER JOIN characters ON characters.uid = character_equipment.character_id WHERE characters.owner_id = {provider.Parameter}", userID);
            foreach(var characterID in equipmentList.Select(x => x.CharacterId).Distinct())
            {
                result.Add(CharacterEquipmentObj.FromEquipmentList(characterID, equipmentList.Where(x => x.CharacterId == characterID).ToList()));
            }
            return result;
        }

        public static async Task<List<CharacterCollectionInfo>> GetCollectionInfo(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<CharacterCollectionInfo>($"SELECT * FROM character_collection WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task UnequipCharacterCostumes(long userID, long characterID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM character_costume WHERE character_id = {provider.Parameter}", characterID);
        }

        public static async Task UpdateDailyDungeonUse(int characterID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE characters SET last_dungeon_use = {provider.Parameter} WHERE uid = {provider.Parameter}", CSPSUtil.GetTimestamp(), characterID);
        }

        public static async Task SetDiedInCronus(int characterID, int grade, AbstractDataProvider provider)
        {
            if (grade == 1)
            {
                await provider.ExecuteQueryNoResult($"UPDATE characters SET died_in_cronus = true WHERE uid = {provider.Parameter}", characterID);
            }
            else if (grade == 2)
            {
                await provider.ExecuteQueryNoResult($"UPDATE characters SET died_in_cronus_hard = true WHERE uid = {provider.Parameter}", characterID);
            }
        }

        public static async Task ReviveCronus(long userID, int seasonID, int grade, AbstractDataProvider provider)
        {
            if (grade == 1)
            {
                await provider.ExecuteQueryNoResult($"UPDATE characters SET died_in_cronus = false WHERE owner_id = {provider.Parameter}", userID);
            }
            else if (grade == 2)
            {
                await provider.ExecuteQueryNoResult($"UPDATE characters SET died_in_cronus_hard = false WHERE owner_id = {provider.Parameter}", userID);
            }
            await provider.ExecuteQueryNoResult($"UPDATE cronus_progress SET next_revive_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter}", CSPSUtil.ToShortTimestamp(CSPSUtil.GetTomorrowTimestamp()), userID, seasonID, grade);
        }
    }
}