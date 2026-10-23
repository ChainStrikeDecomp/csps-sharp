using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class CollectionCharacterWriteGradeRequest : GenericRequestParams
    {
        public int CharGroup { get; set; }
        public int AttackRangeID { get; set; }
        public int Grade { get; set; }
    }
}