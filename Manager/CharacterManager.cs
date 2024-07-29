using CSPS.Data.DBO;
using System;

namespace CSPS.Manager
{
    public class CharacterManager
    {
        public static int CreateCharacterForPlayer(int playerID, int characterID, int leaderID, AbstractDataProvider provider)
        {
            // create a new character for the provider player/character combination
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var character = new CharacterInfo
            {
                OwnerID = playerID, ID = characterID, InsertTime = timestamp,
                SkillLeader = leaderID
            };

            // TODO: lookup the SkillLeader here instead of using a parameter
            var result = provider.Insert("characters", character, new[] { "uid" });

            return result.UID;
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
    }
}