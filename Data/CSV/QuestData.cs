using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class QuestData
{
    public int id;
    public int group; // for training only.
    public int prev; // for unlock
    public int type;
    public int conditionMode;
    public int conditionType;
    public int conditionValue;
    public int rewardId;
}
