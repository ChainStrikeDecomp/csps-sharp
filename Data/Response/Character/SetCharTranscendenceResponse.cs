using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetCharTranscendenceResponse : GenericResponseParams
    {
        public CharacterInfo CharObj { get; set; }
    }
}