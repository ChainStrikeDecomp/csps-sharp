using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.CSV;

public class ItemCraftData
{
    public int id;
    public ItemCraftMaterial baseMaterial;
    public ItemCraftMaterial additionalMaterial;
    public int goldCost;
    public int rewardId;
    public ItemCraftType craftType;
}

public enum ItemCraftType
{
    EQUIPMENT = 1,
    RELIC = 2,
    DIRECTION = 3
}

public class ItemCraftMaterial
{
    public int materialType;
    public int materialId;
    public int materialValue;
}
