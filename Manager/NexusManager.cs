using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class NexusManager
    {
        public static int DEFAULT_NEXUS_ID = 205010;

        public static NexusInfo GetNexusInfoByUserID(long userID, AbstractDataProvider provider)
        {
            var nexus = provider.ExecuteQuery<NexusInfo>($"SELECT * FROM nexus WHERE owner_id = {provider.Parameter}", userID);
            if (nexus.Count == 0) throw new Exception($"No nexus information was found for user with ID {userID}");
            return nexus[0];
        }

        public static List<NexusBuffInfo> GetNexusBuffsByNexusUID(int nexusUID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<NexusBuffInfo>($"SELECT * FROM nexus_buffs WHERE nexus_uid = {provider.Parameter}", nexusUID);
        }

        public static int CreateNexus(long userID, int nexusID, AbstractDataProvider provider)
        {
            var nexus = new NexusInfo()
            {
                OwnerID = userID,
                ID = nexusID
            };
            var result = provider.Insert("nexus", nexus, new[] { "uid" });
            return result.UID;
        }

        public static void CreateNexusBuff(int nexusUID, int buffID, AbstractDataProvider provider)
        {
            provider.Insert("nexus_buffs", new NexusBuffInfo() { ID = buffID, Level = 1, NexusUID = nexusUID });
        }
    }
}