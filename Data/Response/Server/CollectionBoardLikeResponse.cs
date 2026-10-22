using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CollectionBoardLikeResponse : GenericResponseParams
    {
        public List<CollectionBoardObj> CollectionBoardList { get; set; }
        public int LikeCount { get; set; }
    }
}