using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class NexusManager
    {
        public static int DEFAULT_NEXUS_ID = 205010;

        public static async Task<NexusInfo> GetNexusInfoByUserID(long userID, AbstractDataProvider provider)
        {
            var nexus = await provider.ExecuteQuery<NexusInfo>($"SELECT * FROM nexus WHERE owner_id = {provider.Parameter}", userID);
            if (nexus.Count == 0) throw new Exception($"No nexus information was found for user with ID {userID}");
            return nexus[0];
        }

        public static async Task<List<NexusBuffInfo>> GetNexusBuffsByNexusUID(int nexusUID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<NexusBuffInfo>($"SELECT * FROM nexus_buffs WHERE nexus_uid = {provider.Parameter}", nexusUID);
        }

        public static async Task<int> CreateNexus(long userID, int nexusID, AbstractDataProvider provider)
        {
            var nexus = new NexusInfo()
            {
                OwnerID = userID,
                ID = nexusID
            };
            var result = await provider.Insert("nexus", nexus, new[] { "uid" });
            return result.UID;
        }

        public static async Task CreateNexusBuff(int nexusUID, int buffID, AbstractDataProvider provider)
        {
            await provider.Insert("nexus_buffs", new NexusBuffInfo() { ID = buffID, Level = 1, NexusUID = nexusUID });
        }

        public static async Task<NexusBuffInfo?> GetBuffInfo(int nexusUID, int buffID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<NexusBuffInfo>($"SELECT * FROM nexus_buffs WHERE nexus_uid = {provider.Parameter} AND id = {provider.Parameter}", nexusUID, buffID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task UpdateNexusBuff(int nexusUID, int buffID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE nexus_buffs SET level = level + 1 WHERE nexus_uid = {provider.Parameter} AND id = {provider.Parameter}", nexusUID, buffID);
        }

        public static async Task UpdateStatLevel(int nexusUID, int statType, AbstractDataProvider provider)
        {
            var targetStat = GetStatColumn(statType);
            await provider.ExecuteQueryNoResult($"UPDATE nexus SET {targetStat} = {targetStat} + 1 WHERE uid = {provider.Parameter}", nexusUID);
        }

        public static async Task EvolveNexus(int nexusUID, int targetID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE nexus SET id = {provider.Parameter} WHERE uid = {provider.Parameter}", targetID, nexusUID);
        }

        public static string GetStatColumn(int statType)
        {
            switch (statType)
            {
                case 1: return "attack_level";
                case 2: return "defense_level";
                case 4: return "hp_level";
                case 5: return "critical_rate_level";
                case 6: return "critical_damage_rate_level";
                case 8: return "spell_resistance_rate_level";
                default: throw new Exception($"Unknown stat type {statType}");
            }
        }
    }
}