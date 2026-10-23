using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class DailyDungeonMissionObj
{
    public int Count { get; set; }
    public int RewardId { get; set; }
    public int UpdateTime { get; set; }

    public static DailyDungeonMissionObj FromInfo(DailyDungeonEntryInfo info)
    {
        return new()
        {
            Count = info.WinCount,
            RewardId = info.ReceivedReward ? 0 : 1,
            UpdateTime = (int)Math.Clamp(CSPSUtil.GetTomorrowTimestamp() - info.UpdateTime, 0, TimeSpan.TicksPerDay)
        };
    }
}
