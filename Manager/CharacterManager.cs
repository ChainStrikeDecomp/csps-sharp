using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class CharacterManager
    {
        public static int CreateCharacter(int playerID, int characterID, AbstractDataProvider provider)
        {
            // create a new character for the provider player/character combination
            var characterData = CSVManager.Characters[characterID];
            var timestamp = CSPSUtil.GetTimestamp();
            var character = new CharacterInfo
            {
                OwnerID = playerID, ID = characterID, InsertTime = timestamp,
                SkillLeader = characterData.leaderSkillId
            };

            // TODO: lookup the SkillLeader here instead of using a parameter
            var result = provider.Insert("characters", character, new[] { "uid" });
            // TODO: lookup the base ID here instead of using a parameter
            provider.Insert("character_collection", new CharacterCollectionInfo() { UserID = playerID, ID = characterData.baseCharacterId });

            return result.UID;
        }

        public static void SetLobbyCharNum(int playerID, int characterUID, int lobbyNumber, AbstractDataProvider provider)
        {
            provider.ExecuteQueryBatch(new()
            {
                new() { query = $"UPDATE characters SET lobby_char_num = 0 WHERE lobby_char_num = {provider.Parameter} AND owner_id = {provider.Parameter}", args = [lobbyNumber, playerID]},
                new() { query = $"UPDATE characters SET lobby_char_num = {provider.Parameter} WHERE uid = {provider.Parameter} AND owner_id = {provider.Parameter}", args = [lobbyNumber, characterUID, playerID]}
            });
        }

        public static List<CharacterInfo> GetCharacters(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterInfo>($"SELECT * FROM characters WHERE owner_id = {provider.Parameter}", userID);
        }

        public static CharacterInfo GetCharacterByID(int characterID, AbstractDataProvider provider)
        {
            var results = provider.ExecuteQuery<CharacterInfo>($"SELECT * FROM characters WHERE uid = {provider.Parameter}", characterID);
            if (results.Count == 0)
            {
                throw new Exception($"No character found with character UID {characterID}");
            }

            return results[0];
        }

        public static void SetCharacterExperience(int characterID, int level, int experience, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET level = {provider.Parameter}, exp = {provider.Parameter} WHERE uid = {provider.Parameter}", level, experience, characterID);
        }

        public static List<CharacterEquipmentInfo> GetCharacterEquipmentByUserID(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment INNER JOIN characters ON characters.uid = character_equipment.uid WHERE characters.owner_id = {provider.Parameter}", userID);
        }

        public static List<CharacterCollectionInfo> GetCollectionInfo(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterCollectionInfo>($"SELECT * FROM character_collection WHERE user_id = {provider.Parameter}", userID);
        }
    }
}