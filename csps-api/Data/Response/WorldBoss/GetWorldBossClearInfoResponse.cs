using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetWorldBossClearInfoResponse : GenericResponseParams
    {
        public List<WorldBossClearInfo> BossList { get; set; }
    }
}