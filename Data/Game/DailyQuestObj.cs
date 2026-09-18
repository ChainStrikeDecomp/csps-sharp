using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class DailyQuestObj
{
    public int ID { get; set; }
    public int RewardId { get; set; }
    public int ConditionValue { get; set; }
    public long InsertTime { get; set; }
}
