using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class MagicShopInfoRequest : GenericRequestParams
    {
        public bool PaymentRenewal { get; set; }
    }
}