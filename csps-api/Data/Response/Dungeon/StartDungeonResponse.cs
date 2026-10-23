using CSPS.Data.Game;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class StartDungeonResponse : GenericResponseParams
    {
        public DungeonStageObj DungeonStageInfo { get; set; }
    }
}