using CSPS.Data.Game;

namespace CSPS.Data.Response
{
    public class GetEventSummonClaimResponse : GenericResponseParams
    {
        public CharacterObj Character { get; set; }
        public List<CollectionRangeObj> CharCollectionRangeList { get; set; }
    }
}