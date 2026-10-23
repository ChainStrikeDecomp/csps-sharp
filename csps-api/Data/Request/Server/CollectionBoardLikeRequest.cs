using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CollectionBoardLikeRequest : GenericRequestParams
    {
        public int CharGroup { get; set; }
        public int AttackRangeID { get; set; }
        public CollectionSortType SortType { get; set; }
        public int BoardIdx { get; set; }
    }
}