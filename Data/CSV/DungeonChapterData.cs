using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class DungeonChapterData
{
    public int id;
    public int grade;
    public int type;
    public int limitId;
    public Dictionary<int, int> starRewards;
}
