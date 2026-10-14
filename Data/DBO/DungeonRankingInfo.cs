using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class DungeonRankingInfo
{
    public int ID { get; set; }
    public long UserID { get; set; }
    public int SeasonID { get; set; }
    public int CharacterID { get; set; }
    public int StageID { get; set; }
}
