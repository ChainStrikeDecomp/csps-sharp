using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CronusHiddenStageObj
{
    public int StageId { get; set; }
    public int State { get; set; }
    public int Wave { get; set; }
    public int RemainEnterCount { get; set; }
    public int BestClearTime { get; set; }
    public int StartTime { get; set; }
    public int EndTime { get; set; }

    public static CronusHiddenStageObj FromInfo(CronusHiddenStageInfo? info)
    {
        if (info == null) return null;
        return new()
        {
            StageId = info.StageID,
            State = info.State,
            Wave = info.MaxWave,
            RemainEnterCount = info.Entries,
            BestClearTime = info.BestTime,
            StartTime = info.StartTime,
            EndTime = info.EndTime
        };
    }

    public static List<CronusHiddenStageObj> FromInfo(List<CronusHiddenStageInfo> info)
    {
        return info.Select(FromInfo).ToList();
    }
}
