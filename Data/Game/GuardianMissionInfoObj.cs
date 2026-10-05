using CSPS.Data.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class GuardianMissionInfoObj
{
    public int Point { get; set; }
    public int RewardPoint { get; set; }
    public bool IsGuardianReward { get; set; }
    public int GuardianMissionSetId { get; set; }
    public int GuardianMissionRewardId { get; set; }
    public int CurrentDay { get; set; }
    public int MaxPoint { get; set; }
    public long RemainTime { get; set; }
    public List<GuardianMissionList> MissionList { get; set; }
}
