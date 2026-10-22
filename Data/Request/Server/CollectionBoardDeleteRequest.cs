using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CollectionBoardDeleteRequest : GenericRequestParams
    {
        public int BoardIdx { get; set; }
    }
}