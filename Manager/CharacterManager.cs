using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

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
                OwnerID = playerID, ID = characterID, InsertTime = timestamp,
                SkillLeader = characterData.leaderSkillId
            };

            var result = provider.Insert("characters", character, new[] { "uid" });

            var collectionList = GetCollectionInfo(playerID, provider);
            if (!collectionList.Any(x => x.ID == characterData.baseCharacterId))
                provider.Insert("character_collection", new CharacterCollectionInfo() { UserID = playerID, ID = characterData.baseCharacterId });

            return result.UID;
        }

        public static void SetLobbyCharNum(long playerID, int characterUID, int lobbyNumber, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET lobby_char_num = 0 WHERE lobby_char_num = {provider.Parameter} AND owner_id = {provider.Parameter}", lobbyNumber, playerID);
            provider.ExecuteQueryNoResult($"UPDATE characters SET lobby_char_num = {provider.Parameter} WHERE uid = {provider.Parameter} AND owner_id = {provider.Parameter}", lobbyNumber, characterUID, playerID);
        }

        public static List<CharacterInfo> GetCharacters(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterInfo>($"SELECT * FROM characters WHERE owner_id = {provider.Parameter}", userID);
        }

        public static void RemoveCharacter(long userID, long characterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"DELETE FROM characters WHERE owner_id = {provider.Parameter} AND uid = {provider.Parameter}", userID, characterID);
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

        public static void SetCharacterStatType(int characterID, int stat, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE characters SET stat_type = {provider.Parameter} WHERE uid = {provider.Parameter}", stat, characterID);
        }

        public static CharacterEquipmentInfo GetCharacterEquipment(int characterID, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment WHERE uid = {provider.Parameter}", characterID);
            if (result.Count == 0) return new();
            return result[0];
        }

        public static List<CharacterEquipmentInfo> GetCharacterEquipmentByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment INNER JOIN characters ON characters.uid = character_equipment.uid WHERE characters.owner_id = {provider.Parameter}", userID);
        }

        public static List<CharacterCollectionInfo> GetCollectionInfo(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<CharacterCollectionInfo>($"SELECT * FROM character_collection WHERE user_id = {provider.Parameter}", userID);
        }

        public static void UnequipCostume(long userID, long characterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE costumes SET use_char_uid = 0 WHERE owner_id = {provider.Parameter} AND use_char_uid = {provider.Parameter}", userID, characterID);
        }
    }
}