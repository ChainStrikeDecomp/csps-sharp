using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CronusRecordObj
{
    public int SeasonBestFloor { get; set; }
    public int Grade { get; set; }
    public int PrevSeasonBestFloor { get; set; }
    public int TotalBestFloor { get; set; }
    public int ReviveCount { get; set; }
    public long NextReviveChargeTime { get; set; }

    public static CronusRecordObj FromInfo(CronusProgressInfo? current, CronusProgressInfo? previous, int grade, int best)
    {
        var record = new CronusRecordObj()
        {
            SeasonBestFloor = 0,
            Grade = grade,
            PrevSeasonBestFloor = 0,
            TotalBestFloor = best,
            ReviveCount = 1,
            NextReviveChargeTime = 0
        };

        if (current != null)
        {
            record.SeasonBestFloor = current.BestFloor;
            record.ReviveCount = current.NextReviveTime < CSPSUtil.GetShortTimestamp() ? 1 : 0;
            record.NextReviveChargeTime = current.NextReviveTime;
        }

        if (previous != null)
        {
            record.PrevSeasonBestFloor = previous.BestFloor;
        }

        return record;
    }
}
