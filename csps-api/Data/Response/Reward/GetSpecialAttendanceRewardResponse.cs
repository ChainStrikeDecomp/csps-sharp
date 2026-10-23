using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetSpecialAttendanceRewardResponse : GenericResponseParams
    {
        public List<RewardItem> RewardList { get; set; }
    }
}