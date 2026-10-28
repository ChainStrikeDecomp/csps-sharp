using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetLuckBonusResponse : GenericResponseParams
    {
        public int Ranks { get; set; }
        public int Dungeons { get; set; }
        public int Cronus { get; set; }
    }
}