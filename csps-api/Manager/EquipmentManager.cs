using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Shared;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class EquipmentManager
    {
        public static async Task<List<EquipmentInfo>> GetEquipmentByUserID(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<EquipmentInfo>($@"
SELECT equipment.*, COALESCE(character_equipment.character_id, 0) AS use_char_uid 
FROM equipment 
LEFT JOIN character_equipment
ON equipment.uid = character_equipment.equipment_id
WHERE owner_id = {provider.Parameter}", userID);
        }

        public static async Task<List<EquipmentInfo>> GetFreeEquipmentByUserID(long userID, AbstractDataProvider provider)
        {
            var equipment = await GetEquipmentByUserID(userID, provider);
            return equipment.Where(x => x.UseCharUID == 0 && x.Type != 1).ToList();
        }

        public static async Task<List<EquipmentInfo>> GetFreeRelicByUserID(long userID, AbstractDataProvider provider)
        {
            var equipment = await GetEquipmentByUserID(userID, provider);
            return equipment.Where(x => x.UseCharUID == 0 && x.Type == 1).ToList();
        }

        public static async Task<EquipmentInfo> GetEquipmentByID(int equipmentID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<EquipmentInfo>($@"
SELECT equipment.*, COALESCE(character_equipment.character_id, 0) AS use_char_uid 
FROM equipment 
LEFT JOIN character_equipment
ON equipment.uid = character_equipment.equipment_id
WHERE uid = {provider.Parameter}", equipmentID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<EquipmentInfo>> GetEquipmentByCharacterID(int characterID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<EquipmentInfo>($@"
SELECT equipment.*, COALESCE(character_equipment.character_id, 0) AS use_char_uid 
FROM equipment 
LEFT JOIN character_equipment
ON equipment.uid = character_equipment.equipment_id
WHERE character_equipment.character_id = {provider.Parameter}", characterID);
            return result;
        }

        public static async Task<List<EquipmentSubPropertyInfo>> GetEquipmentSubPropertiesByEquipmentUID(int equipmentUID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<EquipmentSubPropertyInfo>($"SELECT * FROM equipment_subs WHERE equipment_uid = {provider.Parameter}", equipmentUID);
        }

        public static async Task<EquipmentSubPropertyInfo?> GetEquipmentSubProperty(int equipmentUID, int slot, AbstractDataProvider provider)
        {
            var values = await provider.ExecuteQuery<EquipmentSubPropertyInfo>($"SELECT * FROM equipment_subs WHERE equipment_uid = {provider.Parameter} AND slot = {provider.Parameter}", equipmentUID, slot);
            if (values.Count == 0) return null;
            return values[0];
        }

        public static async Task<int> CreateEquipment(long userID, int equipmentID, AbstractDataProvider provider)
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
                InsertTime = timestamp,
                Locked = 0,
                EnchantCorrection = 0
            };

            if (CSPSUtil.RandomChoice(equipmentData.prefixRate))
            {
                var prefixOption = CSPSUtil.GetRandomItem(equipmentData.PropertyOptions, x => 1);
                equipment.PrefixOptType = prefixOption.target;
                equipment.PrefixOptValue = Random.Shared.Next(prefixOption.min, prefixOption.max + 1);
            }
            else
            {
                equipment.PrefixOptType = 0;
                equipment.PrefixOptValue = 0;
            }

            var insertedEquipment = await provider.Insert("equipment", equipment, skipColumns);

            var affixCount = CSPSUtil.GetRandomItem(equipmentData.Rates, x => x.weight).count;
            for (var index = 0; index < affixCount; index++)
            {
                await CreateEquipmentSubProperty(insertedEquipment.UID, index, equipmentData.PropertyOptions, provider);
            }

            return insertedEquipment.UID;
        }

        public static async Task<int> CreateEquipment(long userID, EquipmentInfo equipmentTemplate, AbstractDataProvider provider)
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

            var insertedEquipment = await provider.Insert("equipment", equipment, skipColumns);

            for (var index = 0; index < equipmentTemplate.SubOptTypeList.Count; index++)
            {
                var property = new EquipmentSubPropertyInfo()
                {
                    EquipmentUID = insertedEquipment.UID,
                    Slot = index,
                    OptType = equipmentTemplate.SubOptTypeList[index],
                    OptValue = equipmentTemplate.SubOptValueList[index]
                };
                await provider.Insert("equipment_subs", property);
            }

            return insertedEquipment.UID;
        }

        public static async Task CreateEquipmentSubProperty(int equipmentID, int slot, List<EquipmentData.OptionData> options, AbstractDataProvider provider)
        {
            var equipmentDetail = await GetEquipmentByID(equipmentID, provider);
            var existingOptions = (await GetEquipmentSubPropertiesByEquipmentUID(equipmentID, provider)).Select(x => x.OptType);
            var filteredOptions = options.Where(x => !existingOptions.Contains(x.target) && x.target != equipmentDetail.PrefixOptType && x.target != equipmentDetail.MainOptType);
            var propertyOption = CSPSUtil.GetRandomItem(filteredOptions, x => 1);
            var property = new EquipmentSubPropertyInfo()
            {
                EquipmentUID = equipmentID,
                Slot = slot,
                OptType = propertyOption.target,
                OptValue = Random.Shared.Next(propertyOption.min, propertyOption.max + 1)
            };
            await provider.Insert("equipment_subs", property);
        }

        public static async Task BoostEquipmentSubProperty(int equipmentID, int slot, List<EquipmentData.OptionData> options, AbstractDataProvider provider)
        {
            var property = await GetEquipmentSubProperty(equipmentID, slot, provider);
            if (property == null) throw new Exception($"Can't update subproperty in slot {slot} for equipment {equipmentID} - does not exist.");

            var option = options.FirstOrDefault(x => x.target == property.OptType);
            if (option == null) throw new Exception($"Can't update subproperty in slot {slot} for equipment {equipmentID} - invalid subproperty type.");

            var boostValue = Random.Shared.Next(option.min, option.max + 1);
            await provider.ExecuteQueryNoResult($"UPDATE equipment_subs SET opt_value = opt_value + {provider.Parameter} WHERE equipment_uid = {provider.Parameter} AND slot = {provider.Parameter}", boostValue, equipmentID, slot);
        }

        public static async Task UnequipEquipment(long userID, int characterID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM character_equipment WHERE character_id = {provider.Parameter}", characterID);
        }

        public static async Task DeleteEquipment(int equipmentID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM equipment_subs WHERE equipment_uid = {provider.Parameter}", equipmentID);
            await provider.ExecuteQueryNoResult($"DELETE FROM equipment WHERE uid = {provider.Parameter}", equipmentID);
        }

        public static async Task<CharacterEquipmentInfo?> GetEquipmentInSlot(int characterID, int slot, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment WHERE character_id = {provider.Parameter} AND slot = {provider.Parameter}", characterID, slot);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task<CharacterEquipmentInfo?> GetEquipmentAssignmentInfo(int equipmentID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<CharacterEquipmentInfo>($"SELECT * FROM character_equipment WHERE equipment_id = {provider.Parameter}", equipmentID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task InstallCharacterEquipment(int characterID, int equipmentID, int slot, AbstractDataProvider provider)
        {
            if (await GetEquipmentInSlot(characterID, slot, provider) == null)
            {
                await provider.Insert("character_equipment", new CharacterEquipmentInfo() { CharacterId = characterID, EquipmentId = equipmentID, Slot = slot });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE character_equipment SET equipment_id = {provider.Parameter} WHERE character_id = {provider.Parameter} AND slot = {provider.Parameter}", equipmentID, characterID, slot);
            }
        }

        public static async Task UninstallCharacterEquipment(int characterID, int equipmentID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM character_equipment WHERE character_id = {provider.Parameter} AND equipment_id = {provider.Parameter}", characterID, equipmentID);
        }

        public static async Task SetEquipmentLevel(int equipmentID, int level, int stat, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE equipment SET level = {provider.Parameter}, enchant_correction = 0, main_opt_value = main_opt_value + {provider.Parameter} WHERE uid = {provider.Parameter}", level, stat, equipmentID);
        }

        public static async Task AddUpgradeBoostChance(int equipmentID, int boost, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE equipment SET enchant_correction = enchant_correction + {provider.Parameter} WHERE uid = {provider.Parameter}", boost, equipmentID);
        }

        public static async Task LockEquipment(int equipmentID, int locked, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE equipment SET locked = {provider.Parameter} WHERE uid = {provider.Parameter}", locked, equipmentID);
        }

        public static async Task DeleteCostume(int costumeID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM costumes WHERE uid = {provider.Parameter}", costumeID);
        }

        public static async Task<CostumeInfo?> GetCostumeByID(int costumeID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CostumeInfo>($@"
SELECT costumes.*, COALESCE(character_costume.character_id, 0) AS equipped_character_id 
FROM costumes 
LEFT JOIN character_costume
ON costumes.uid = character_costume.costume_id
WHERE uid = {provider.Parameter}", costumeID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<CharacterCostumeInfo?> GetCharacterCostume(int characterId, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CharacterCostumeInfo>($"SELECT * FROM character_costume WHERE character_id = {provider.Parameter}", characterId);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<CharacterCostumeInfo?> GetCostumeAssignmentInfo(int costumeId, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<CharacterCostumeInfo>($"SELECT * FROM character_costume WHERE costume_id = {provider.Parameter}", costumeId);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<CostumeInfo> CreateCostume(long userID, int costumeID, AbstractDataProvider provider)
        {
            return await provider.Insert("costumes", new CostumeInfo() 
            {
                OwnerID = userID,
                ID = costumeID,
                StatType = 1,
                ChangeCount = 0,
                Visible = 0,
                Locked = false,
                InsertTime = CSPSUtil.GetTimestamp()
            }, new string[] { "uid", "equipped_character_id" });
        }

        public static async Task InstallCharacterCostume(int characterId, int costumeId, AbstractDataProvider provider)
        {
            await provider.Insert("character_costume", new CharacterCostumeInfo() { CharacterId = characterId, CostumeId = costumeId });
        }

        public static async Task UninstallCharacterCostume(int costumeId, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM character_costume WHERE costume_id = {provider.Parameter}", costumeId);
        }

        public static async Task SetCostumeLockStatus(int costumeID, bool locked, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE costumes SET locked = {provider.Parameter} WHERE uid = {provider.Parameter}", locked, costumeID);
        }

        public static async Task SetCostumeVisibleStatus(int costumeID, int visibility, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE costumes SET visible = {provider.Parameter} WHERE uid = {provider.Parameter}", visibility, costumeID);
        }

        public static async Task SetCostumeStatType(int costumeID, int type, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE costumes SET stat_type = {provider.Parameter}, change_count = change_count + 1 WHERE uid = {provider.Parameter}", type, costumeID);
        }
    }
}