using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class TutorialInfo
    { 
        public long UserID { get; set; }
        public int TutorialID { get; set; }
        public int OrderID { get; set; }
    }

    public class QuestInfo
    {
        public long UserID { get; set; }
        public int ID { get; set; }
        public int Type { get; set; }
        public int OpenCondition { get; set; }
        public int OpenValue { get; set; }
        public int ConditionMode { get; set; }
        public int ConditionType { get; set; }
        public int ConditionValue { get; set; }
        public int RewardID { get; set; }
        public long InsertTime { get; set; }
    }
}