using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossAttackMainResponse : GenericResponseParams
    {
        public WorldBossAttackSeasonObj SeasonInfo { get; set; }
        public WorldBossAttackRankObj WorldBossAttackDamageRank { get; set; }
        public WorldBossAttackRankObj WorldBossAttackJoinRank { get; set; }
        public List<WorldBossBanInfoObj> BanInfoList { get; set; }
        public WorldBossGoodsObj GoodsBuyInfo { get; set; }
        public long FromDamage { get; set; }
    }
}