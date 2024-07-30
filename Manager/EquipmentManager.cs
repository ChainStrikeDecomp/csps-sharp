using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class EquipmentManager
    {
        public static List<EquipmentInfo> GetEquipmentByUserID(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<EquipmentInfo>($"SELECT * FROM equipment WHERE owner_id = {provider.Parameter}", userID);
        }

        public static List<EquipmentSubPropertyInfo> GetEquipmentSubPropertiesByEquipmentUID(int equipmentUID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<EquipmentSubPropertyInfo>($"SELECT * FROM equipment_subs WHERE equipment_uid = {provider.Parameter}", equipmentUID);
        }
    }
}