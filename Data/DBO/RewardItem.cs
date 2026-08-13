using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class RewardItem
    {
        public int RewardId { get; set; }
        public int ItemType { get; set; }
        public int ItemId { get; set; }
        public int ItemIndex { get; set; }
        public List<RewardItem.Object> RewardItemObjList { get; set; }

        public class Object
        {
            public int ItemId { get; set; }
            public int Count { get; set; }
        }
    }
}