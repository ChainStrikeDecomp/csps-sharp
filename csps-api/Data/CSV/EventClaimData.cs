using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.CSV;

public class EventClaimData
{
    public int eventID;
    public int claimID;
    public List<int> questID;
    public int pointID;
    public int rewardPoints;
    public int rewardPackage;
    public int claimLimit;
}
