using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class BuyEnergyOfDimensionRequest : GenericRequestParams
    {
        public int StageID { get; set; }
    }
}