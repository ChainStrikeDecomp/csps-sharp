using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.DBO;

public class EventQuestInfo
{
    public long UserID { get; set; }
    public int EventID { get; set; }
    public int QuestID { get; set; }
    public int Progress { get; set; }
}
