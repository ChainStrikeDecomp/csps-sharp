using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data.CSV;

public class EventSectionData
{
    public int eventID;
    public EventSectionType sectionType;
    public List<int> sectionParameters;
    public int lockTrackingID;
    public string lockTrackingKey;
    public string lockTrackingValue;
}

public enum EventSectionType
{
    IGNORE = 0,
    TITLE = 1,
    DESCRIPTION = 2,
    SUBTITLE = 3,
    COMPLETION_REWARD = 4,
    POINT_TRACKER = 5,
    PROGRESS_REWARD_LARGE = 6,
    CHARACTER_SUMMON = 7,
    CHARACTER_SKILLUP = 8,
    CRAFT_GEAR = 9,
}