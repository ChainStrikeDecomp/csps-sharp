using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class UltimateTranscendenceData
{
    public int transLevel;
    public CharacterMaterial mainMaterial;
    public Dictionary<int, CharacterMaterial> directionMaterial;
    public int goldCost;
    public int minLevel;
    public int maxLevel;
}
