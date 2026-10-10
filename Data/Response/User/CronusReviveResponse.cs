using CSPS.Data.Game;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CronusReviveResponse : GenericResponseParams
    {
        public CronusRecordObj CronusRecord { get; set; }
        public List<CharacterObj> CharList { get; set; }
    }
}