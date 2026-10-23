using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS.Data;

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