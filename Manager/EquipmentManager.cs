using CSPS.Data.CSV;
using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class EquipmentManager
    {
        public static List<EquipmentInfo> GetEquipmentByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<EquipmentInfo>($"SELECT * FROM equipment WHERE owner_id = {provider.Parameter}", userID);
        }

        public static EquipmentInfo GetEquipmentByID(int equipmentID, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<EquipmentInfo>($"SELECT * FROM equipment WHERE uid = {provider.Parameter}", equipmentID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static List<EquipmentSubPropertyInfo> GetEquipmentSubPropertiesByEquipmentUID(int equipmentUID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<EquipmentSubPropertyInfo>($"SELECT * FROM equipment_subs WHERE equipment_uid = {provider.Parameter}", equipmentUID);
        }

        public static int CreateEquipment(long userID, int equipmentID, AbstractDataProvider provider)
        {
            var equipmentData = CSVManager.Equipment[equipmentID];
            var timestamp = CSPSUtil.GetTimestamp();

            var skipColumns = new[] { "uid", "sub_opt_type_list", "sub_opt_value_list" };

            var equipment = new EquipmentInfo()
            {
                OwnerID = userID,
                ID = equipmentID,
                Type = equipmentData.type,
                Grade = equipmentData.grade,
                MainOptType = equipmentData.mainStat,
                MainOptValue = equipmentData.mainValue,
                InsertTime = timestamp
            };

            if (CSPSUtil.RandomChoice(equipmentData.prefixRate))
            {
                var prefixOption = CSPSUtil.GetRandomItem(equipmentData.PropertyOptions, x => 1);
                equipment.PrefixOptType = prefixOption.target;
                equipment.PrefixOptValue = Random.Shared.Next(prefixOption.min, prefixOption.max + 1);
            }
            else
            {
                skipColumns = new[] { "uid", "sub_opt_type_list", "sub_opt_value_list", "prefix_opt_type", "prefix_opt_value" };
            }

            var insertedEquipment = provider.Insert("equipment", equipment, skipColumns);

            var affixCount = CSPSUtil.GetRandomItem(equipmentData.Rates, x => x.weight).count;
            for (var index = 0; index < affixCount; index++) 
            {
                CreateEquipmentSubProperty(userID, insertedEquipment.UID, equipmentData.PropertyOptions, provider);
            }

            return insertedEquipment.UID;
        }

        private static void CreateEquipmentSubProperty(long userID, int equipmentID, List<EquipmentData.OptionData> options, AbstractDataProvider provider)
        {
            var propertyOption = CSPSUtil.GetRandomItem(options, x => 1);
            var property = new EquipmentSubPropertyInfo()
            {
                EquipmentUID = equipmentID,
                OptType = propertyOption.target,
                OptValue = Random.Shared.Next(propertyOption.min, propertyOption.max + 1)
            };
            provider.Insert("equipment_subs", property, new[] { "uid" });
        }

        public static void UnequipEquipment(long userID, long characterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE equipment SET use_char_uid = 0 WHERE owner_id = {provider.Parameter} AND use_char_uid = {provider.Parameter}", userID, characterID);
        }
    }
}