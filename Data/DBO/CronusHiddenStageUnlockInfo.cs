using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CronusHiddenStageUnlockInfo
{
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int Grade { get; set; }
    public int StageID { get; set; }
    public int UnlockID { get; set; }
}
