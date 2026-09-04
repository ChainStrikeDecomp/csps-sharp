using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class RewardItem
    {
        public int RewardId { get; set; }
        public int ItemType { get; set; }
        public int ItemId { get; set; }
        public int ItemIndex { get; set; }
        // this can be an item, character, equipment, or costume.
        public List<object> RewardItemObjList { get; set; }

        public class Object
        {
            public int ItemId { get; set; }
            public int Count { get; set; }
        }
    }
}