using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CollectionBoardWriteResponse : GenericResponseParams
    {
        public List<CollectionBoardObj> CollectionBoardList { get; set; }
        public bool IsEnd { get; set; }
    }
}