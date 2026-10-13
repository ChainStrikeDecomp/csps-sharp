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
            return provider.ExecuteQuery<EquipmentInfo>($@"
SELECT equipment.*, COALESCE(character_equipment.character_id, 0) AS use_char_uid 
FROM equipment 
LEFT JOIN character_equipment
ON equipment.uid = character_equipment.equipment_id
WHERE owner_id = {provider.Parameter}", userID);
        }

        public static EquipmentInfo GetEquipmentByID(int equipmentID, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<EquipmentInfo>($@"
SELECT equipment.*, COALESCE(character_equipment.character_id, 0) AS use_char_uid 
FROM equipment 
LEFT JOIN character_equipment
ON equipment.uid = character_equipment.equipment_id
WHERE uid = {provider.Parameter}", equipmentID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static List<EquipmentInfo> GetEquipmentByCharacterID(int characterID, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<EquipmentInfo>($@"
SELECT equipment.*, COALESCE(character_equipment.character_id, 0) AS use_char_uid 
FROM equipment 
LEFT JOIN character_equipment
ON equipment.uid = character_equipment.equipment_id
WHERE character_equipment.character_id = {provider.Parameter}", characterID);
            return result;
        }

        public static List<EquipmentSubPropertyInfo> GetEquipmentSubPropertiesByEquipmentUID(int equipmentUID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<EquipmentSubPropertyInfo>($"SELECT * FROM equipment_subs WHERE equipment_uid = {provider.Parameter}", equipmentUID);
        }

        public static EquipmentSubPropertyInfo? GetEquipmentSubProperty(int equipmentUID, int slot, AbstractDataProvider provider)
        {
            var values = provider.ExecuteQuery<EquipmentSubPropertyInfo>($"SELECT * FROM equipment_subs WHERE equipment_uid = {provider.Parameter} AND slot = {provider.Parameter}", equipmentUID, slot);
            if (values.Count == 0) return null;
            return values[0];
        }

        public static int CreateEquipment(long userID, int equipmentID, AbstractDataProvider provider)
        {
            var equipmentData = CSVManager.Equipment[equipmentID];
            var timestamp = CSPSUtil.GetTimestamp();

            var skipColumns = new[] { "uid", "use_char_uid", "sub_opt_type_list", "sub_opt_value_list" };

            var equipment = new EquipmentInfo()
            {
                OwnerID = userID,
                ID = equipmentID,
                Type = equipmentData.slot,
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
                skipColumns = new[] { "uid", "use_char_uid", "sub_opt_type_list", "sub_opt_value_list", "prefix_opt_type", "prefix_opt_value" };
            }

            var insertedEquipment = provider.Insert("equipment", equipment, skipColumns);

            var affixCount = CSPSUtil.GetRandomItem(equipmentData.Rates, x => x.weight).count;
            for (var index = 0; index < affixCount; index++)
            {
                CreateEquipmentSubProperty(insertedEquipment.UID, index, equipmentData.PropertyOptions, provider);
            }

            return insertedEquipment.UID;
        }

        public static int CreateEquipment(long userID, EquipmentInfo equipmentTemplate, AbstractDataProvider provider)
        {
            var equipmentData = CSVManager.Equipment[equipmentTemplate.ID];
            var timestamp = CSPSUtil.GetTimestamp();

            var skipColumns = new[] { "uid", "use_char_uid", "sub_opt_type_list", "sub_opt_value_list" };

            var equipment = new EquipmentInfo()
            {
                OwnerID = userID,
                ID = equipmentTemplate.ID,
                Type = equipmentData.slot,
                Grade = equipmentData.grade,
                MainOptType = equipmentData.mainStat,
                MainOptValue = equipmentData.mainValue,
                PrefixOptType = equipmentTemplate.PrefixOptType,
                PrefixOptValue = equipmentTemplate.PrefixOptValue,
                InsertTime = timestamp
            };

            var insertedEquipment = provider.Insert("equipment", equipment, skipColumns);

            for (var index = 0; index < equipmentTemplate.SubOptTypeList.Count; index++)
            {
                var property = new EquipmentSubPropertyInfo()
                {
                    EquipmentUID = insertedEquipment.UID,
                    Slot = index,
                    OptType = equipmentTemplate.SubOptTypeList[index],
                    OptValue = equipmentTemplate.SubOptValueList[index]
                };
                provider.Insert("equipment_subs", property);
            }

            return insertedEquipment.UID;
        }

        public static void CreateEquipmentSubProperty(int equipmentID, int slot, List<EquipmentData.OptionData> options, AbstractDataProvider provider)
        {
            var equipmentDetail = GetEquipmentByID(equipmentID, provider);
            var existingOptions = GetEquipmentSubPropertiesByEquipmentUID(equipmentID, provider).Select(x => x.OptType);
            var filteredOptions = options.Where(x => !existingOptions.Contains(x.target) && x.target != equipmentDetail.PrefixOptType);
            var propertyOption = CSPSUtil.GetRandomItem(filteredOptions, x => 1);
            var property = new EquipmentSubPropertyInfo()
            {
                EquipmentUID = equipmentID,
                Slot = slot,
                OptType = propertyOption.target,
                OptValue = Random.Shared.Next(propertyOption.min, propertyOption.max + 1)
            };
            provider.Insert("equipment_subs", property);
        }

        public static void BoostEquipmentSubProperty(int equipmentID, int slot, List<EquipmentData.OptionData> options, AbstractDataProvider provider)
        {
            var property = GetEquipmentSubProperty(equipmentID, slot, provider);
            if (property == null) throw new Exception($"Can't update subproperty in slot {slot} for equipment {equipmentID} - does not exist.");

            var option = options.FirstOrDefault(x => x.target == property.OptType);
            if (option == null) throw new Exception($"Can't update subproperty in slot {slot} for equipment {equipmentID} - invalid subproperty type.");

            var boostValue = Random.Shared.Next(option.min, option.max + 1);
            provider.ExecuteQueryNoResult($"UPDATE equipment_subs SET opt_value = opt_value + {provider.Parameter} WHERE equipment_uid = {provider.Parameter} AND slot = {provider.Parameter}", boostValue, equipmentID, slot);
        }

        public static void UnequipEquipment(long userID, int characterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"DELETE FROM character_equipment WHERE character_id = {provider.Parameter}", characterID);
        }

        public static void DeleteEquipment(int equipmentID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"DELETE FROM equipment_subs WHERE equipment_uid = {provider.Parameter}", equipmentID);
            provider.ExecuteQueryNoResult($"DELETE FROM equipment WHERE uid = {provider.Parameter}", equipmentID);
        }

        public static CharacterEquipmentInfo? GetEquipmentInSlot(int characterID, int slot, AbstractDataProvider provider)
        {
            var results = provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment WHERE character_id = {provider.Parameter} AND slot = {provider.Parameter}", characterID, slot);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static CharacterEquipmentInfo? GetEquipmentAssignmentInfo(int equipmentID, AbstractDataProvider provider)
        {
            var results = provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment WHERE equipment_id = {provider.Parameter}", equipmentID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static void InstallCharacterEquipment(int characterID, int equipmentID, int slot, AbstractDataProvider provider)
        {
            if (GetEquipmentInSlot(characterID, slot, provider) == null)
            {
                provider.Insert("character_equipment", new CharacterEquipmentInfo() { CharacterId = characterID, EquipmentId = equipmentID, Slot = slot });
            }
            else
            {
                provider.ExecuteQueryNoResult($"UPDATE character_equipment SET equipment_id = {provider.Parameter} WHERE character_id = {provider.Parameter} AND slot = {provider.Parameter}", equipmentID, characterID, slot);
            }
        }

        public static void UninstallCharacterEquipment(int characterID, int equipmentID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"DELETE FROM character_equipment WHERE character_id = {provider.Parameter} AND equipment_id = {provider.Parameter}", characterID, equipmentID);
        }

        public static void SetEquipmentLevel(int equipmentID, int level, int stat, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE equipment SET level = {provider.Parameter}, enchant_correction = 0, main_opt_value = main_opt_value + {provider.Parameter} WHERE uid = {provider.Parameter}", level, stat, equipmentID);
        }

        public static void AddUpgradeBoostChance(int equipmentID, int boost, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE equipment SET enchant_correction = enchant_correction + {provider.Parameter} WHERE uid = {provider.Parameter}", boost, equipmentID);
        }

        public static void LockEquipment(int equipmentID, int locked, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE equipment SET locked = {provider.Parameter} WHERE uid = {provider.Parameter}", locked, equipmentID);
        }

        public static void DeleteCostume(int costumeID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"DELETE FROM costumes WHERE uid = {provider.Parameter}", costumeID);
        }

        public static CostumeInfo? GetCostumeByID(int costumeID, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<CostumeInfo>($@"
SELECT costumes.*, COALESCE(character_costume.character_id, 0) AS equipped_character_id 
FROM costumes 
LEFT JOIN character_costume
ON costumes.uid = character_costume.costume_id
WHERE uid = {provider.Parameter}", costumeID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static CharacterCostumeInfo? GetCharacterCostume(int characterId, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<CharacterCostumeInfo>($"SELECT * FROM character_costume WHERE character_id = {provider.Parameter}", characterId);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static CharacterCostumeInfo? GetCostumeAssignmentInfo(int costumeId, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<CharacterCostumeInfo>($"SELECT * FROM character_costume WHERE costume_id = {provider.Parameter}", costumeId);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static CostumeInfo CreateCostume(long userID, int costumeID, AbstractDataProvider provider)
        {
            return provider.Insert("costumes", new CostumeInfo() 
            {
                OwnerID = userID,
                ID = costumeID,
                StatType = 1,
                EquippedCharacterID = 0,
                ChangeCount = 0,
                Visible = 0,
                Locked = false,
                InsertTime = CSPSUtil.GetTimestamp()
            }, new string[] { "uid" });
        }

        public static void InstallCharacterCostume(int characterId, int costumeId, AbstractDataProvider provider)
        {
            provider.Insert("character_costume", new CharacterCostumeInfo() { CharacterId = characterId, CostumeId = costumeId });
        }

        public static void UninstallCharacterCostume(int costumeId, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"DELETE FROM character_costume WHERE costume_id = {provider.Parameter}", costumeId);
        }

        public static void SetCostumeLockStatus(int costumeID, bool locked, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE costumes SET locked = {provider.Parameter} WHERE uid = {provider.Parameter}", locked, costumeID);
        }

        public static void SetCostumeVisibleStatus(int costumeID, int visibility, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE costumes SET visible = {provider.Parameter} WHERE uid = {provider.Parameter}", visibility, costumeID);
        }

        public static void SetCostumeStatType(int costumeID, int type, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE costumes SET stat_type = {provider.Parameter}, change_count = change_count + 1 WHERE uid = {provider.Parameter}", type, costumeID);
        }
    }
}