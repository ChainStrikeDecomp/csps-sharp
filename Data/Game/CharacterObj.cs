using CSPS.Data.DBO;
using CSPS.Manager;

namespace CSPS.Data.Game
{
    public class CharacterObj
    {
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

        public static List<CharacterObj> FromCharacterInfo(List<CharacterInfo> info)
        {
            var result = new List<CharacterObj>();
            foreach(var character in info)
            {
                result.Add(FromCharacterInfo(character));
            }
            return result;
        }

        public static CharacterObj FromCharacterInfo(CharacterInfo info)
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
                GetApiCode = info.GetApiCode,
                InsertTime = info.InsertTime
            };
        }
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