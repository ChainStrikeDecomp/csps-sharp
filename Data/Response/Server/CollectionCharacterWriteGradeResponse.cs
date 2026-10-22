using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CollectionCharacterWriteGradeResponse : GenericResponseParams
    {
        public int TotalNumPeople { get; set; }
        public float AvgGrade { get; set; }
        public int GiveGrade { get; set; }
    }
}