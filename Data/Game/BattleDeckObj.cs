using CSPS.Data.DBO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class BattleDeckObj
{
    public int UID { get; set; }
    [JsonProperty("x_location")]
    public int XLocation { get; set; }
    [JsonProperty("y_location")]
    public int YLocation { get; set; }
    public int IsLeader { get; set; }
    public int Type { get; set; }

    public static BattleDeckObj FromInfo(BattleDeckPlacementInfo placement)
    {
        return new BattleDeckObj()
        {
            UID = placement.CharacterID,
            XLocation = placement.xLocation,
            YLocation = placement.yLocation,
            IsLeader = placement.IsLeader ? 1 : 0,
            Type = (int)placement.CharacterType
        };
    }

    public static List<BattleDeckObj> FromInfo(List<BattleDeckPlacementInfo> placements)
    {
        return placements.Select(FromInfo).ToList();
    }

    public static List<List<BattleDeckObj>> FromInfo(List<BattleDeckInfo> info, List<BattleDeckPlacementInfo> placements)
    {
        return info.Select(x => FromInfo(placements.Where(y => y.DeckID == x.DeckID).ToList())).ToList();
    }
}
