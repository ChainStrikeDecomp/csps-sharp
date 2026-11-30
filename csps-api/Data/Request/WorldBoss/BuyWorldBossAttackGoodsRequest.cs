using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class BuyWorldBossAttackGoodsRequest : GenericRequestParams
    {
        public int Season { get; set; }
    }
}