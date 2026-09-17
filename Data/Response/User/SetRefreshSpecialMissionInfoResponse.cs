using CSPS.Data.Game;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetRefreshSpecialMissionInfoResponse : GenericResponseParams
    {
        public List<SpecialMissionLogObj> SpecialMissionLogList { get; set; }
    }
}