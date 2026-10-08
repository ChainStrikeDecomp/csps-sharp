using CSPS.Data.DBO;
using CSPS.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CronusSeasonHiddenObj
{
    public int StageId { get; set; }
    public string DiscovererNickName { get; set; }
    public int State { get; set; }

    public static CronusSeasonHiddenObj FromInfo(CronusCreditInfo info, CronusHiddenStageInfo? stage)
    {
        return new()
        {
            StageId = info.StageID,
            DiscovererNickName = info.FirstUserName,
            State = stage?.State ?? 0
        };
    }

    public static List<CronusSeasonHiddenObj> FromInfo(List<CronusCreditInfo> info, List<CronusHiddenStageInfo> stages)
    {
        var result = new List<CronusSeasonHiddenObj>();

        foreach(var credit in info)
        {
            var matchingStage = stages.FirstOrDefault(x => x.StageID == credit.StageID);
            result.Add(FromInfo(credit, matchingStage));
        }

        return result;
    }
}
