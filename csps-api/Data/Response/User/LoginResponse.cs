using CSPS.Data.DBO;
using CSPS.Data.Game;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class LoginResponse : GenericResponseParams
    {
        public CombinedUserInfo UserInfo { get; set; }
        public GuildUserInfo GuildUser { get; set; }
        public List<CharacterObj> CharList { get; set; }
        public List<DungeonEnterLimitLogObj> DungeonEnterLimitList { get; set; }
        public CombinedNexusInfo Nexus { get; set; }
        public Dictionary<int, ObjectBuffInfo> ObjectBuffs { get; set; }
        public List<ItemInfo> ItemInventoryList { get; set; }
        public List<EquipmentInfo> TotalEquipmentList { get; set; }
        public List<CharacterEquipmentObj> CharEquipmentList { get; set; }
        public List<TutorialInfo> TutorialList { get; set; }
        public List<QuestProgressObj> QuestAchievementList { get; set; }
        public List<ChapterStarRewardInfo> DungeonChapterStarRewardList { get; set; }
        public List<BattleSeasonInfo> BattleSeasonList { get; set; }
        public bool NewUser { get; set; } = false;
        public string CryptKey { get; set; }
        public string CryptIV { get; set; }
        public string CountryCode { get; set; }
        public int SummonPoint { get; set; }
        public int FivestarSelectPoint { get; set; }
        public int LegendaryCombinationSelectPoint { get; set; }
        public string SessionKey { get; set; }
        public int BlueSword { get; set; }
        public int RedSword { get; set; }
        public List<CharacterCostumeObj> CostumeList { get; set; }
        public List<int> DungeonSrankRewardList { get; set; }
        public List<FreeSummonLog> CharSummonLogList { get; set; }
        public List<SpecialMissionLogObj> SpecialMissionLogList { get; set; }
        public List<BackgroundObj> BackgroundList { get; set; }
        public List<QuestProgressObj> DailyQuestList { get; set; }
        public int StoryRemainReward { get; set; } = 0;

        // unknown/unimplemented fields
        public object IsFriendshipRealTimeBattleObj { get; set; } = null;
        public object IsRealTimeBattleObj { get; set; } = null;
        public object[] RealTimeBattleServerInfo { get; set; } = new object[0];
        public object[] ControlList { get; set; } = new object[0];
        public object[] RealTimeList { get; set; } = new object[0];
        public int TzOffset { get; set; } = 0;
        public int CheatMode { get; set; } = 0;
    }
}