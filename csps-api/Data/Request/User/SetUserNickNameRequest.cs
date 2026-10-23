using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class SetUserNickNameRequest : GenericRequestParams
    {
        public string Nickname { get; set; }
        public bool NewUser { get; set; }
    }
}