using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.CSV;

public class EventClaimData
{
    public int eventID;
    public int claimID;
    public EventClaimType claimType;
    public List<int> extraData;
    public int pointID;
    public int rewardPoints;
    public int rewardPackage;
    public int claimLimit;
}

public enum EventClaimType
{
    COMPLETION = 0,
    PROGRESS = 1,
    PURCHASE = 2
}
