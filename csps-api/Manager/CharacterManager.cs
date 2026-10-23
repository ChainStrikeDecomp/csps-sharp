using CSPS.Chat;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Shared;

namespace CSPS.Manager
{
    public class CharacterManager
    {
        public static int CreateCharacter(long playerID, int characterID, AbstractDataProvider provider)
        {
            // create a new character for the provider player/character combination
            var characterData = CSVManager.Characters[characterID];
            var timestamp = CSPSUtil.GetTimestamp();
            var character = new CharacterInfo
            {
                OwnerID = playerID, ID = characterID, InsertTime = timestamp
            };

            var result = provider.Insert("characters", character, new[] { "uid" });

            var collectionList = GetCollectionInfo(playerID, provider);
            if (!collectionList.Any(x => x.ID == characterData.baseCharacterId))
                provider.Insert("character_collection", new CharacterCollectionInfo() { UserID = playerID, ID = characterData.baseCharacterId });

            if (characterData.currentGrade >= 5)
            {
                CSPSUtil.MakeAcquire(playerID, CHAT_ACQUIRE_TYPE.CharSummon, RequestExtension.CharacterObjFromCharacterInfo(result));
            }

            return result.UID;
        }

        public static void SetLobbyCharNum(long playerID, int characterUID, int lobbyNumber, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET lobby_assignment = 0 WHERE lobby_assignment = {provider.Parameter} AND owner_id = {provider.Parameter}", lobbyNumber, playerID);
            provider.ExecuteQueryNoResult($"UPDATE characters SET lobby_assignment = {provider.Parameter} WHERE uid = {provider.Parameter} AND owner_id = {provider.Parameter}", lobbyNumber, characterUID, playerID);
        }

        public static void RemoveLobbyCharacters(long playerID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET lobby_assignment = 0 WHERE owner_id = {provider.Parameter}", playerID);
        }

        public static List<CharacterInfo> GetCharacters(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterInfo>($"SELECT * FROM characters WHERE owner_id = {provider.Parameter}", userID);
        }

        public static void RemoveCharacter(long userID, long characterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"DELETE FROM characters WHERE owner_id = {provider.Parameter} AND uid = {provider.Parameter}", userID, characterID);
        }

        public static CharacterInfo? GetCharacterByID(int characterID, AbstractDataProvider provider)
        {
            var results = provider.ExecuteQuery<CharacterInfo>($"SELECT * FROM characters WHERE uid = {provider.Parameter}", characterID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static void SetCharacterExperience(int characterID, int level, int experience, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET level = {provider.Parameter}, experience = {provider.Parameter} WHERE uid = {provider.Parameter}", level, experience, characterID);
        }

        public static void SetCharacterPowerUpExperience(int characterID, int level, int experience, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET enchant_level = {provider.Parameter}, enchant_experience = {provider.Parameter} WHERE uid = {provider.Parameter}", level, experience, characterID);
        }

        public static void SetCharacterStatType(int characterID, int stat, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET stat_type = {provider.Parameter} WHERE uid = {provider.Parameter}", stat, characterID);
        }

        public static void SetCharacterLockStatus(int characterID, bool locked, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET locked = {provider.Parameter} WHERE uid = {provider.Parameter}", locked, characterID);
        }

        public static void IncreaseSkillLevel(int characterID, int skillIndex, AbstractDataProvider provider)
        {
            var targetSkill = $"skill_{skillIndex+1}_level";
            provider.ExecuteQueryNoResult($"UPDATE characters SET {targetSkill} = {targetSkill} + 1 WHERE uid = {provider.Parameter}", characterID);
        }

        public static void SetCharacterEvolved(int characterID, int newTableID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($@"
                UPDATE characters 
                SET id = {provider.Parameter}, level = 1, experience = 0,
                enchant_level = 0, enchant_experience = 0
                WHERE uid = {provider.Parameter}
            ", newTableID, characterID);
        }

        public static void SetCharacterAwakened(int characterID, int newTableID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($@"
                UPDATE characters 
                SET id = {provider.Parameter}
                WHERE uid = {provider.Parameter}
            ", newTableID, characterID);
        }

        public static void AddCharacterUltimateTranscendence(int characterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($@"
                UPDATE characters 
                SET transcendence_level = transcendence_level + 1
                WHERE uid = {provider.Parameter}
            ", characterID);
        }

        public static List<CharacterEquipmentInfo> GetCharacterEquipment(int characterID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment WHERE character_id = {provider.Parameter}", characterID);
        }

        public static List<CharacterEquipmentObj> GetCharacterEquipmentByUserID(long userID, AbstractDataProvider provider)
        {
            var result = new List<CharacterEquipmentObj>();
            var equipmentList = provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment INNER JOIN characters ON characters.uid = character_equipment.character_id WHERE characters.owner_id = {provider.Parameter}", userID);
            foreach(var characterID in equipmentList.Select(x => x.CharacterId).Distinct())
            {
                result.Add(CharacterEquipmentObj.FromEquipmentList(characterID, equipmentList.Where(x => x.CharacterId == characterID).ToList()));
            }
            return result;
        }

        public static List<CharacterCollectionInfo> GetCollectionInfo(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterCollectionInfo>($"SELECT * FROM character_collection WHERE user_id = {provider.Parameter}", userID);
        }

        public static void UnequipCharacterCostumes(long userID, long characterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"DELETE FROM character_costume WHERE character_id = {provider.Parameter}", characterID);
        }

        public static void UpdateDailyDungeonUse(int characterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET last_dungeon_use = {provider.Parameter} WHERE uid = {provider.Parameter}", CSPSUtil.GetTimestamp(), characterID);
        }

        public static void SetDiedInCronus(int characterID, int grade, AbstractDataProvider provider)
        {
            if (grade == 1)
            {
                provider.ExecuteQueryNoResult($"UPDATE characters SET died_in_cronus = true WHERE uid = {provider.Parameter}", characterID);
            }
            else if (grade == 2)
            {
                provider.ExecuteQueryNoResult($"UPDATE characters SET died_in_cronus_hard = true WHERE uid = {provider.Parameter}", characterID);
            }
        }

        public static void ReviveCronus(long userID, int seasonID, int grade, AbstractDataProvider provider)
        {
            if (grade == 1)
            {
                provider.ExecuteQueryNoResult($"UPDATE characters SET died_in_cronus = false WHERE owner_id = {provider.Parameter}", userID);
            }
            else if (grade == 2)
            {
                provider.ExecuteQueryNoResult($"UPDATE characters SET died_in_cronus_hard = false WHERE owner_id = {provider.Parameter}", userID);
            }
            provider.ExecuteQueryNoResult($"UPDATE cronus_progress SET next_revive_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter}", CSPSUtil.ToShortTimestamp(CSPSUtil.GetTomorrowTimestamp()), userID, seasonID, grade);
        }
    }
}