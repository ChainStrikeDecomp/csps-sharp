using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetMailBoxItemRewardRequest : GenericRequestParams
    {
        public List<int> MailIndexList { get; set; }
        public List<int> SwitchRewardIdList { get; set; }
    }
}