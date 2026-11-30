using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class EndWorldBossAttackResponse : GenericResponseParams
    {
        public List<RewardItem> RewardItemList { get; set; }
        public List<WorldBossAttackPlayerRankObj> DamageRank { get; set; }
        public long Damage { get; set; }
        public long LastDamage { get; set; }
        public List<WorldBossBanInfoObj> BanInfoList { get; set; }
        public WorldBossGoodsObj GoodsBuyInfo { get; set; }
        public DungeonEnterLimitLogObj DungeonEnterLimitLogObj { get; set; }
    }
}