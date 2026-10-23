using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class DailyQuestCompletionInfo
{
    public int ID { get; set; }
    public long UserID { get; set; }
    public int QuestID { get; set; }
    public int Progress { get; set; }
    public bool IsCleared { get; set; }
    public long InsertTime { get; set; }
}
