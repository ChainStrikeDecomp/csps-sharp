namespace CSPS.Data.DBO
{
    public class CharacterInfo
    {
        public long OwnerID { get; set; }
        public int UID { get; set; }
        public int ID { get; set; }
        public int Level { get; set; } = 1;
        public int CharType { get; set; } = 0;
        public int Awaken { get; set; } = 0;
        public int Exp { get; set; } = 0;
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
        public int SkillLeader { get; set; } = 0;
        public int SkillLeaderLevel { get; set; } = 1;
        public int IsLock { get; set; } = 0;
        public int EnchantExp { get; set; } = 0;
        public int EnchantLevel { get; set; } = 0;
        public int CronusDie { get; set; } = 0;
        public int CronusHardDie { get; set; } = 0;
        public int GuildBattleDie { get; set; } = 0;
        public int DaydungeonUsedTime { get; set; } = 0;
        public int LobbyCharNum { get; set; } = 0;
        public int StatType { get; set; } = 0;
        public int ExpeditionState { get; set; } = 0;
        public int UltimateTranscendenceLevel { get; set; } = 0;
        public int GetApiCode { get; set; } = 1;
        public long InsertTime { get; set; }
    }

    public class CharacterEquipmentInfo
    {
        public int UID { get; set; }
        public int Equipment1UID { get; set; }
        public int Equipment2UID { get; set; }
        public int Equipment3UID { get; set; }
        public int Equipment4UID { get; set; }
        public int Equipment5UID { get; set; }
        public int Equipment6UID { get; set; }
        public int EquipmentAwaken1 { get; set; }
        public int EquipmentAwaken2 { get; set; }
    }

    public class CharacterCostumeInfo
    {
        public int Uid { get; set; }
        public int Id { get; set; }
        public int StatType { get; set; }
        public int UseCharUid { get; set; }
        public int ChangeCnt { get; set; }
        public int IsVisible { get; set; }
        public int IsLock { get; set; }
        public long InsertTime { get; set; }
    }

    public class CharacterCollectionInfo
    {
        public long UserID { get; set; }
        public int ID { get; set; }
    }
}