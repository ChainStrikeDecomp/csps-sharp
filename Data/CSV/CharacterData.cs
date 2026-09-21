using CSPS.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class CharacterData
{
    public int id;
    public int naturalGrade;
    public int currentGrade;
    public int transcendance;
    public int awakened;
    public int maxLevel;
    public int upgradeId;
    public int groupId;
    public int leaderSkillId;
    public int materialType;
    public int attackRange;
    public int conversionStones;
    public int legendType;
    public List<int> skillIdList;

    public int baseCharacterId
    {
        get
        {
            var characterData = CSVManager.Characters[id];
            while (true)
            {
                var parentData = CSVManager.Characters.Values.FirstOrDefault(x => x.upgradeId == characterData.id);
                if (parentData == null || parentData.id == 0)
                {
                    return characterData.id;
                }
                characterData = parentData;
            }
        }
    }
}
