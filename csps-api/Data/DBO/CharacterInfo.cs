using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CharacterInfo
{
    public long OwnerID { get; set; }
    public int UID { get; set; }
    public int ID { get; set; }
    public int Level { get; set; } = 1;
    public int Type { get; set; } = 0;
    public int Experience { get; set; } = 0;
    public int UpgradeState { get; set; } = 0;
    public int BattleDeck { get; set; } = 0;
    public int GuildBattleDeck { get; set; } = 0;
    public int Skill1Level { get; set; } = 1;
    public int Skill2Level { get; set; } = 1;
    public int Skill3Level { get; set; } = 1;
    public int Skill4Level { get; set; } = 1;
    public int Skill5Level { get; set; } = 1;
    public int Skill6Level { get; set; } = 1;
    public int Skill7Level { get; set; } = 1;
    public int LeaderSkillLevel { get; set; } = 1;
    public bool Locked { get; set; } = false;
    public int EnchantExperience { get; set; } = 0;
    public int EnchantLevel { get; set; } = 0;
    public bool DiedInCronus { get; set; } = false;
    public bool DiedInCronusHard { get; set; } = false;
    public bool DiedInGuild { get; set; } = false;
    public long LastDungeonUse { get; set; } = 0;
    public int LobbyAssignment { get; set; } = 0;
    public int StatType { get; set; } = 0;
    public int ExpeditionState { get; set; } = 0;
    public int TranscendenceLevel { get; set; } = 0;
    public int GetApiCode { get; set; } = 1;
    public long InsertTime { get; set; }
}
