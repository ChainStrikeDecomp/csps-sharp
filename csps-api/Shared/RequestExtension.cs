using CSPS.Data;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Manager;

namespace CSPS.Shared;

public class RequestExtension
{
    public static HiveUserInfo HiveUserFromLoginRequest(LoginRequest loginRequest)
    {
        return new()
        {
            PlayerID = loginRequest.PlayerID,
            Channel = loginRequest.Channel,
            ChannelID = loginRequest.ChannelID,
            ChannelDID = loginRequest.ChannelDID,
            HubPicture = loginRequest.HubPicture,
            GameIndex = loginRequest.GameIndex,
            AppVersion = loginRequest.AppVersion,
            PatchVersion = loginRequest.PatchVersion,
            ServerVersion = loginRequest.ServerVersion,
            NetworkType = loginRequest.NetworkType,
            Country = loginRequest.Country,
            DeviceLanguage = loginRequest.DeviceLanguage,
            DeviceModel = loginRequest.DeviceModel,
            OsVersion = loginRequest.OSVersion,
            GameLanguage = loginRequest.GameLanguage,
            IsEmulator = loginRequest.IsEmulator,
            IsRepackaged = loginRequest.IsRepackaged,
            Funnels = loginRequest.Funnels
        };
    }

    public static List<CharacterObj> CharacterObjFromCharacterInfo(List<CharacterInfo> info)
    {
        var result = new List<CharacterObj>();
        foreach (var character in info)
        {
            result.Add(CharacterObjFromCharacterInfo(character));
        }
        return result;
    }

    public static CharacterObj CharacterObjFromCharacterInfo(CharacterInfo info)
    {
        var characterData = CSVManager.Characters[info.ID];
        return new()
        {
            ID = info.ID,
            UID = info.UID,
            Level = info.Level,
            CharType = info.Type,
            Awaken = characterData.awakened,
            Exp = info.Experience,
            UpgradeState = info.UpgradeState,
            BattleDeck = info.BattleDeck,
            GuildBattleDeck = info.GuildBattleDeck,
            Skill1Level = info.Skill1Level,
            Skill2Level = info.Skill2Level,
            Skill3Level = info.Skill3Level,
            Skill4Level = info.Skill4Level,
            Skill5Level = info.Skill5Level,
            Skill6Level = info.Skill6Level,
            Skill7Level = info.Skill7Level,
            SkillLeaderLevel = info.LeaderSkillLevel,
            SkillLeader = characterData.leaderSkillId,
            IsLock = info.Locked ? 1 : 0,
            EnchantExp = info.EnchantExperience,
            EnchantLevel = info.EnchantLevel,
            CronusDie = info.DiedInCronus ? 1 : 0,
            CronusHardDie = info.DiedInCronusHard ? 1 : 0,
            GuildBattleDie = info.DiedInGuild ? 1 : 0,
            DaydungeonUsedTime = info.LastDungeonUse,
            LobbyCharNum = info.LobbyAssignment,
            StatType = info.StatType,
            ExpeditionState = info.ExpeditionState,
            UltimateTranscendenceLevel = info.TranscendenceLevel,
            ChainSkillLevelList = info.TranscendenceLevel != 0 ? [1] : [0],
            GetApiCode = info.GetApiCode,
            InsertTime = info.InsertTime
        };
    }
}
