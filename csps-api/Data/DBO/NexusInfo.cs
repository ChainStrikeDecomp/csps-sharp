using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class NexusInfo
    {
        public long OwnerID { get; set; }
        public int UID { get; set; }
        public int ID { get; set; } = 205010;
        public int AttackLevel { get; set; } = 1;
        public int DefenseLevel { get; set; } = 1;
        public int HpLevel { get; set; } = 1;
        public int CriticalRateLevel { get; set; } = 1;
        public int CriticalDamageRateLevel { get; set; } = 1;
        public int SpellResistanceRateLevel { get; set; } = 1;
        public int Skill1Level { get; set; } = 1;
        public int Skill2Level { get; set; } = 1;
        public int Skill3Level { get; set; } = 1;
        public int Skill4Level { get; set; } = 1;
        public int Skill5Level { get; set; } = 1;
        public int Skill6Level { get; set; } = 1;
        public int Skill7Level { get; set; } = 1;

        public int GetStatLevel(int statType)
        {
            switch (statType)
            {
                case 1: return AttackLevel;
                case 2: return DefenseLevel;
                case 4: return HpLevel;
                case 5: return CriticalRateLevel;
                case 6: return CriticalDamageRateLevel;
                case 8: return SpellResistanceRateLevel;
                default: throw new Exception($"Unknown stat type {statType}");
            }
        }
    }

    public class NexusBuffInfo
    {
        public int NexusUID { get; set; }
        public int ID { get; set; }
        public int Level { get; set; } = 1;
    }

    public class CombinedNexusInfo
    {
        public long OwnerID { get; set; }
        public int UID { get; set; }
        public int ID { get; set; }
        public int AttackLevel { get; set; }
        public int DefenseLevel { get; set; }
        public int HpLevel { get; set; }
        public int CriticalRateLevel { get; set; }
        public int CriticalDamageRateLevel { get; set; }
        public int SpellResistanceRateLevel { get; set; }
        public int Skill1Level { get; set; }
        public int Skill2Level { get; set; }
        public int Skill3Level { get; set; }
        public int Skill4Level { get; set; }
        public int Skill5Level { get; set; }
        public int Skill6Level { get; set; }
        public int Skill7Level { get; set; }
        public Dictionary<int, NexusBuffInfo> BuffList { get; set; }

        public CombinedNexusInfo(NexusInfo nexus, List<NexusBuffInfo> buffs)
        {
            OwnerID = nexus.OwnerID;
            UID = nexus.UID;
            ID = nexus.ID;
            AttackLevel = nexus.AttackLevel;
            DefenseLevel = nexus.DefenseLevel;
            HpLevel = nexus.HpLevel;
            CriticalRateLevel = nexus.CriticalRateLevel;
            CriticalDamageRateLevel = nexus.CriticalDamageRateLevel;
            SpellResistanceRateLevel = nexus.SpellResistanceRateLevel;
            Skill1Level = nexus.Skill1Level;
            Skill2Level = nexus.Skill2Level;
            Skill3Level = nexus.Skill3Level;
            Skill4Level = nexus.Skill4Level;
            Skill5Level = nexus.Skill5Level;
            Skill6Level = nexus.Skill6Level;
            Skill7Level = nexus.Skill7Level;

            BuffList = new();
            foreach(var buff in buffs)
            {
                BuffList[buff.ID] = buff;
            }
        }
    }
}