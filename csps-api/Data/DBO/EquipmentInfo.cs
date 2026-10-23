using CSPS.Data.Game;
using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class EquipmentInfo
    {
        public long OwnerID { get; set; }
        public int UID { get; set; }
        public int ID { get; set; }
        public int Type { get; set; }
        public int Grade { get; set; }
        public int UseCharUID { get; set; } = 0;
        public int Level { get; set; } = 0;
        public int MainOptType { get; set; }
        public int MainOptValue { get; set; }
        public int PrefixOptType { get; set; }
        public int PrefixOptValue { get; set; }
        public int Locked { get; set; } = 0;
        public int EnchantCorrection { get; set; } = 0;
        public int GetApiCode { get; set; } = 1;
        public long InsertTime { get; set; }
        public List<int> SubOptTypeList { get; set; } = new();
        public List<int> SubOptValueList { get; set; } = new();

        public void SetSubProperties(List<EquipmentSubPropertyInfo> subProperties)
        {
            foreach(var property in subProperties.OrderBy(x => x.Slot))
            {
                SubOptTypeList.Add(property.OptType);
                SubOptValueList.Add(property.OptValue);
            }
        }

        public EquipmentObj ConvertToObj()
        {
            return new()
            {
                OwnerID = OwnerID,
                UID = UID,
                ID = ID,
                Type = Type,
                Grade = Grade,
                UseCharUID = UseCharUID,
                Level = Level,
                MainOptType = MainOptType,
                MainOptValue = MainOptValue,
                PrefixOptType = PrefixOptType,
                PrefixOptValue = PrefixOptValue,
                Locked = Locked,
                EnchantCorrection = EnchantCorrection,
                GetApiCode = GetApiCode,
                InsertTime = InsertTime,
                SubOptTypeList = SubOptTypeList,
                SubOptValueList = SubOptValueList
            };
        }
    }

    public class EquipmentSubPropertyInfo
    {
        public int EquipmentUID { get; set; }
        public int Slot { get; set; }
        public int OptType { get; set; }
        public int OptValue { get; set; }
    }
}