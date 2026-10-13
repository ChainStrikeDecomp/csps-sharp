using CSPS.Data.DBO;
using CSPS.Manager;
using CSPS.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class MagicShopSlotObj
{
    public int SlotNumber { get; set; }
    public int Type { get; set; }
    public int RewardID { get; set; }
    public int RewardValue { get; set; }
    public int GoodsType { get; set; }
    public int GoodsPrice { get; set; }
    public EquipmentInfo? Equipment { get; set; }

    public static List<MagicShopSlotObj> FromInfo(List<MagicShopSlotInfo> info, List<MagicShopEquipmentInfo> equip)
    {
        var result = new List<MagicShopSlotObj>();

        foreach (var slot in info)
        {
            result.Add(FromInfo(slot, equip));
        }

        return result;
    }

    public static MagicShopSlotObj FromInfo(MagicShopSlotInfo info, List<MagicShopEquipmentInfo> equip)
    {
        if (info.RewardType == ItemConstants.GOODS_EQUIPMENT)
        {
            var equipDetail = equip.Where(x => x.SlotNumber == info.SlotNumber && x.PropertySlot != -1).ToList();
            var prefixDetail = equip.Where(x => x.SlotNumber == info.SlotNumber && x.PropertySlot == -1).FirstOrDefault();

            var equipmentData = CSVManager.Equipment[info.RewardID];
            var result = new MagicShopSlotObj()
            {
                SlotNumber = info.SlotNumber + 1,
                Type = info.Purchased ? 0 : info.RewardType,
                RewardID = info.RewardID,
                RewardValue = info.RewardValue,
                GoodsType = ItemConstants.GOODS_GOLD,
                GoodsPrice = (int)Math.Floor(ItemConstants.EQUIPMENT_PURCHASE_COST[equipmentData.grade - 1] * ItemConstants.EQUIPMENT_PURCHASE_MULTI[equipDetail.Count]),
                Equipment = new()
                {
                    OwnerID = info.UserID,
                    UID = 0,
                    ID = info.RewardID,
                    Type = equipmentData.type,
                    Grade = equipmentData.grade,
                    UseCharUID = 0,
                    Level = 0,
                    MainOptType = equipmentData.mainStat,
                    MainOptValue = equipmentData.mainValue,
                    PrefixOptType = 0,
                    PrefixOptValue = 0,
                    Locked = 0,
                    EnchantCorrection = 0,
                    GetApiCode = 0,
                    InsertTime = 0,
                    SubOptTypeList = new(),
                    SubOptValueList = new()
                }
            };

            if (prefixDetail != null)
            {
                result.Equipment.PrefixOptType = prefixDetail.OptType;
                result.Equipment.PrefixOptValue = prefixDetail.OptValue;
            }

            result.Equipment.SetSubProperties(equipDetail.Select(x => new EquipmentSubPropertyInfo()
            {
                EquipmentUID = 0,
                Slot = x.PropertySlot,
                OptType = x.OptType,
                OptValue = x.OptValue
            }).ToList());

            return result;
        }
        else if (info.RewardType == ItemConstants.GOODS_CHAR)
        {
            var characterData = CSVManager.Characters[info.RewardID];
            return new()
            {
                SlotNumber = info.SlotNumber + 1,
                Type = info.Purchased ? 0 : info.RewardType,
                RewardID = info.RewardID,
                RewardValue = info.RewardValue,
                GoodsType = ItemConstants.CHARACTER_PURCHASE_TYPE[characterData.currentGrade - 1],
                GoodsPrice = ItemConstants.CHARACTER_PURCHASE_COST[characterData.currentGrade - 1],
                Equipment = null
            };
        }
        else
        {
            var itemData = CSVManager.Goods[info.RewardType];
            return new()
            {
                SlotNumber = info.SlotNumber + 1,
                Type = info.Purchased ? 0 : info.RewardType,
                RewardID = info.RewardID,
                RewardValue = info.RewardValue,
                GoodsType = ItemConstants.GOODS_GOLD,
                GoodsPrice = itemData.purchasePrice,
                Equipment = null
            };
        }
    }
}
