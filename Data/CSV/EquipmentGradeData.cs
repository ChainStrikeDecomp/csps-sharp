using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class EquipmentGradeData
{
    public int id;
    public int enchantLevel;
    public int enchantCost;
    public int maxLevel;
    public List<int> uninstallCost;
    public int sellValue;
    public List<int> disassembleCost;
    public List<int> disassembleValue;
    public CharacterMaterial awakenCost;
    public int upgradeChance;
    public int upgradeBoost;
}
