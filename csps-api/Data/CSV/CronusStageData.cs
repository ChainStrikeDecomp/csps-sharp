using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class CronusStageData
{
    public int id;
    public int season;
    public int grade;
    public bool hidden;
    public int floor;
    public int firstClearReward;
    public List<int> hiddenStages;
    public List<int> missions;
}
