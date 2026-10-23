using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetCharRepresentativeResponse : GenericResponseParams
    {
        public CombinedUserInfo UserData { get; set; }
    }
}