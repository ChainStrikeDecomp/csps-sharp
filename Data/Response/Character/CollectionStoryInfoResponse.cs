using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CollectionStoryInfoResponse : GenericResponseParams
    {
        public List<int> CharacterGroupList { get; set; }
        public List<CollectionStoryObj> CharCollectionStoryList { get; set; }
    }
}