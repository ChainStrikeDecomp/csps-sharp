using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetCharUltimateTranscendenceResponse : GenericResponseParams
    {
        public CharacterObj CharObj { get; set; }
    }
}