using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetVisitFriendResponse : GenericResponseParams
    {
        public CombinedUserInfo UserInfo { get; set; }
        public List<CharacterCostumeInfo> CostumeList { get; set; }
        public List<CharacterInfo> CharList { get; set; }
        public List<CharacterEquipmentInfo> CharEquipmentList { get; set; }
        public List<EquipmentInfo> TotalEquipmentList { get; set; }
        public CombinedNexusInfo Nexus { get; set; }
        public List<CollectionRangeObj> CharCollectionRangeList { get; set; }
    }
}