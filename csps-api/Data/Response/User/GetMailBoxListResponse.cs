using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetMailBoxListResponse : GenericResponseParams
    {
        public List<MailBoxObj> MailBoxList { get; set; }
    }
}