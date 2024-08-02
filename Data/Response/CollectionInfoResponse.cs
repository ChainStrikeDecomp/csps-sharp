using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CollectionInfoResponse : GenericResponseParams
    {
        public List<int> CharacterIDList { get; set; }
    }
}