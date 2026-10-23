using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CollectionBoardReadMoreResponse : GenericResponseParams
    {
        public List<CollectionBoardObj> CollectionBoardList { get; set; }
        public bool IsEnd { get; set; }
        public int TotalNumPeople { get; set; }
        public float AvgGrade { get; set; }
        public int GiveGrade { get; set; }
    }
}