using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class CharacterGradeData
{
    public int id;
    public int sellValue;
    public List<CharacterMaterial> evolutionCost;
    public int evolutionGoldCost;
    public List<CharacterMaterial> awakenCost;
    public int awakenGoldCost;
    public int legendAwakenSoulCost;
    public int enchantExpRequired;
    public Dictionary<int, int> enchantExp; // grade -> exp amount granted
    public int enchantGoldCost;
    public CharacterMaterial transcendCost;
    public int transcendGoldCost;
    public int legendTranscendGoldCost;
    public int conversionGoldCost;

    public int NaturalGrade { get => (int)Math.Floor((id % 100000) / 10000f); }
    public int CurrentGrade { get => (int)Math.Floor((id % 10000) / 1000f); }
    public int AttackRange { get => id % 1000; }
    public bool IsLegend { get => id >= 100000; }
}

public class CharacterMaterial
{
    public int materialType;
    public int materialValue;
}
