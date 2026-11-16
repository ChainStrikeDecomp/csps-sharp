using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetEventSkillUpResponse : GenericResponseParams
    {
        public CharacterObj Char { get; set; }
    }
}