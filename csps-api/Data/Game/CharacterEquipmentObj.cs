using CSPS.Data.DBO;
using CSPS.Manager;
using GenHTTP.Api.Protocol;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CharacterEquipmentObj
{
    public int UID { get; set; }
    [JsonProperty(PropertyName = "equipment_1_uid")]
    public int Equipment1UID { get; set; }
    [JsonProperty(PropertyName = "equipment_2_uid")]
    public int Equipment2UID { get; set; }
    [JsonProperty(PropertyName = "equipment_3_uid")]
    public int Equipment3UID { get; set; }
    [JsonProperty(PropertyName = "equipment_4_uid")]
    public int Equipment4UID { get; set; }
    [JsonProperty(PropertyName = "equipment_5_uid")]
    public int Equipment5UID { get; set; }
    [JsonProperty(PropertyName = "equipment_6_uid")]
    public int Equipment6UID { get; set; }
    [JsonProperty(PropertyName = "equipment_awaken_1")]
    public int EquipmentAwaken1 { get; set; }
    [JsonProperty(PropertyName = "equipment_awaken_2")]
    public int EquipmentAwaken2 { get; set; }

    public static async Task<CharacterEquipmentObj> FromEquipmentList(int characterID, AbstractDataProvider provider)
    {
        return FromEquipmentList(characterID, await CharacterManager.GetCharacterEquipment(characterID, provider));
    }

    public static CharacterEquipmentObj FromEquipmentList(int characterID, List<CharacterEquipmentInfo> equipmentList)
    {
        var result = new CharacterEquipmentObj() { UID = characterID };

        foreach (var equipment in equipmentList)
        {
            if (equipment.CharacterId != characterID) throw new Exception($"Equipment with UID {equipment.EquipmentId} is assigned to a different character during equipment info building.");
            switch (equipment.Slot)
            {
                case 1:
                    result.Equipment1UID = equipment.EquipmentId;
                    break;
                case 2:
                    result.Equipment2UID = equipment.EquipmentId;
                    break;
                case 3:
                    result.Equipment3UID = equipment.EquipmentId;
                    break;
                case 4:
                    result.Equipment4UID = equipment.EquipmentId;
                    break;
                case 5:
                    result.Equipment5UID = equipment.EquipmentId;
                    break;
                case 6:
                    result.Equipment6UID = equipment.EquipmentId;
                    break;
                case 7:
                    result.EquipmentAwaken1 = equipment.EquipmentId;
                    break;
                case 8:
                    result.EquipmentAwaken2 = equipment.EquipmentId;
                    break;
                default:
                    throw new Exception($"Equipment with UID {equipment.EquipmentId} is assigned to an invalid slot number {equipment.Slot}.");
            }
        }
        return result;
    }
}
