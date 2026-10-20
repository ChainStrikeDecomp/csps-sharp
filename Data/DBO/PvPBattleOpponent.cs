using CSPS.Data.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class PvPBattleOpponent
{
    public long UserID { get; set; }
    public long OpponentID { get; set; }
    public long SlotNumber { get; set; }
    public EPvPBattleResultType State { get; set; }
}
