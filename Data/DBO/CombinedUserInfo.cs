using CSPS.Data.Request;

namespace CSPS.Data.DBO
{
    public class CombinedUserInfo
    {
        // fields from game_users
        public long UserID { get; set; }
        public string Nickname { get; set; }
        public int Exp { get; set; }
        public int Level { get; set; }
        public long LastLoginTime { get; set; }
        public int ActingCnt { get; set; }
        public int WorldBossMaxPoint { get; set; }
        public int CharSlotCnt { get; set; }
        public int EquipmentSlotCnt { get; set; }
        public int RelicSlotCnt { get; set; }
        public int CostumeSlotCnt { get; set; }
        public int Representative { get; set; }
        public int RepresentativeId { get; set; }
        public int RepresentativeCostumeId { get; set; }

        // fields from hive_users
        public long PlayerID { get; set; }
        public string Channel { get; set; }
        public string ChannelID { get; set; }
        public long ChannelDID { get; set; }
        public string HubPicture { get; set; }
        public string GameIndex { get; set; }
        public int NetworkType { get; set; }
        public string Country { get; set; }
        public string DeviceLanguage { get; set; }
        public string DeviceModel { get; set; }
        public string OsVersion { get; set; }
        public string GameLanguage { get; set; }
        public int IsEmulator { get; set; }
        public long InsertTime { get; set; }
        public long UpdateTime { get; set; }

        // generated or default-value-only fields
        public string LastAppVersion { get; set; }
        public long ActingUpdateTime { get; set; }
        public int UserState { get; set; }
        public int PushState { get; set; }
        public string IdpPgs { get; set; }
        public string IdpGameCenter { get; set; }
        public string IdpFacebook { get; set; }
        public string IdpHive { get; set; }
        public string HubCountry { get; set; }
        public string RealTimeBattleUserId { get; set; }

        public CombinedUserInfo(HiveUserInfo hive, GameUserInfo game)
        {
            PlayerID = hive.PlayerID;
            Channel = hive.Channel;
            ChannelID = hive.ChannelID;
            ChannelDID = hive.ChannelDID;
            HubPicture = hive.HubPicture;
            GameIndex = hive.GameIndex;
            NetworkType = hive.NetworkType;
            Country = hive.Country;
            DeviceLanguage = hive.DeviceLanguage;
            DeviceModel = hive.DeviceModel;
            OsVersion = hive.OsVersion;
            GameLanguage = hive.GameLanguage;
            IsEmulator = hive.IsEmulator;
            InsertTime = hive.InsertTime;
            UpdateTime = hive.UpdateTime;

            UserID = game.UserID;
            Nickname = game.Nickname;
            Level = game.Level;
            Exp = game.Exp;
            LastLoginTime = game.LastLoginTime;
            ActingCnt = game.ActingCnt;
            WorldBossMaxPoint = game.WorldBossMaxPoint;
            CharSlotCnt = game.CharSlotCnt;
            EquipmentSlotCnt = game.EquipmentSlotCnt;
            RelicSlotCnt = game.RelicSlotCnt;
            CostumeSlotCnt = game.CostumeSlotCnt;
            Representative = game.Representative;
            RepresentativeId = game.RepresentativeId;
            RepresentativeCostumeId = game.RepresentativeCostumeId;

            LastAppVersion = hive.AppVersion;
            ActingUpdateTime = game.LastLoginTime;
            UserState = 0;
            PushState = 0;
            IdpPgs = "";
            IdpGameCenter = "";
            IdpFacebook = "";
            IdpHive = "";
            HubCountry = hive.Country;
            RealTimeBattleUserId = $"CSDP::{game.UserID}";
        }
    }

    public class HiveUserInfo
    {
        public long PlayerID { get; set; }
        public string Channel { get; set; }
        public string ChannelID { get; set; }
        public long ChannelDID { get; set; }
        public string HubPicture { get; set; }
        public string GameIndex { get; set; }
        public string AppVersion { get; set; }
        public string PatchVersion { get; set; }
        public string ServerVersion { get; set; }
        public int NetworkType { get; set; }
        public string Country { get; set; }
        public string DeviceLanguage { get; set; }
        public string DeviceModel { get; set; }
        public string OsVersion { get; set; }
        public string GameLanguage { get; set; }
        public int IsEmulator { get; set; }
        public int IsRepackaged { get; set; } = 0;
        public string Funnels { get; set; } = "";
        public string ProviderID { get; set; } = "";
        public long InsertTime { get; set; }
        public long UpdateTime { get; set; }

        public HiveUserInfo() { }

        public HiveUserInfo(LoginRequest loginRequest)
        {
            PlayerID = loginRequest.PlayerID;
            Channel = loginRequest.Channel;
            ChannelID = loginRequest.ChannelID;
            ChannelDID = loginRequest.ChannelDID;
            HubPicture = loginRequest.HubPicture;
            GameIndex = loginRequest.GameIndex;
            AppVersion = loginRequest.AppVersion;
            PatchVersion = loginRequest.PatchVersion;
            ServerVersion = loginRequest.ServerVersion;
            NetworkType = loginRequest.NetworkType;
            Country = loginRequest.Country;
            DeviceLanguage = loginRequest.DeviceLanguage;
            DeviceModel = loginRequest.DeviceModel;
            OsVersion = loginRequest.OSVersion;
            GameLanguage = loginRequest.GameLanguage;
            IsEmulator = loginRequest.IsEmulator;
            IsRepackaged = loginRequest.IsRepackaged;
            Funnels = loginRequest.Funnels;
        }

        public HiveUserInfo(HiveUserInfo other)
        {
            PlayerID = other.PlayerID;
            Channel = other.Channel ?? "hive";
            ChannelID = other.ChannelID ?? "0";
            ChannelDID = other.ChannelDID;
            HubPicture = other.HubPicture ?? "";
            GameIndex = other.GameIndex ?? "2829";
            AppVersion = other.AppVersion ?? "0.1";
            PatchVersion = other.PatchVersion ?? "";
            ServerVersion = other.ServerVersion ?? "";
            NetworkType = other.NetworkType;
            Country = other.Country ?? "US";
            DeviceLanguage = other.DeviceLanguage ?? "English";
            DeviceModel = other.DeviceModel ?? "";
            OsVersion = other.OsVersion ?? "";
            GameLanguage = other.GameLanguage ?? "en";
            IsEmulator = other.IsEmulator;
            IsRepackaged = other.IsRepackaged;
            Funnels = other.Funnels ?? "";
            ProviderID = other.ProviderID ?? "";
        }
    }

    public class GameUserInfo
    {
        public long HiveID { get; set; }
        public long UserID { get; set; }
        public string Nickname { get; set; }
        public int Exp { get; set; }
        public int Level { get; set; }
        public long LastLoginTime { get; set; }
        public int ActingCnt { get; set; }
        public int WorldBossMaxPoint { get; set; }
        public int CharSlotCnt { get; set; }
        public int EquipmentSlotCnt { get; set; }
        public int RelicSlotCnt { get; set; }
        public int CostumeSlotCnt { get; set; }
        public int Representative { get; set; }
        public int RepresentativeId { get; set; }
        public int RepresentativeCostumeId { get; set; }
    }
}