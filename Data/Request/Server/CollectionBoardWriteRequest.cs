using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CollectionBoardWriteRequest : GenericRequestParams
    {
        public int CharGroup { get; set; }
        public int AttackRangeID { get; set; }
        public CollectionSortType SortType { get; set; }
        public string Comment { get; set; }
        public int CharUID { get; set; }
    }
}