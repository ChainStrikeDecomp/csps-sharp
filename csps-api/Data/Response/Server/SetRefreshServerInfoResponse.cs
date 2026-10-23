using CSPS.Data.Game;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetRefreshServerInfoResponse : GenericResponseParams
    {
        public List<DungeonEnterLimitLogObj> DungeonEnterLimitList { get; set; }
        public List<ShopObj> ShopList { get; set; }
        public WorldBossAttackSeasonObj WorldBossAttackInfo { get; set; }
    }
}