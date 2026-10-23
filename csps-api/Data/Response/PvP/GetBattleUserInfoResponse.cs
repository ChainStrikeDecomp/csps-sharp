using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetBattleUserInfoResponse : GenericResponseParams
    {
        public List<CollectionRangeObj> CharCollectionRangeList { get; set; }
        public List<BattleCharacter> BattleCharInfoList { get; set; }
        public BattleNexus BattleNexusInfo { get; set; }
        public CombinedUserInfo UserInfo { get; set; }
    }
}