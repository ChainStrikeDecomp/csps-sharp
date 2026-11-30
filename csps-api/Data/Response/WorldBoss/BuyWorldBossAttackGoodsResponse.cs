using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class BuyWorldBossAttackGoodsResponse : GenericResponseParams
    {
        public List<WorldBossBanInfoObj> BanInfoList { get; set; }
    }
}