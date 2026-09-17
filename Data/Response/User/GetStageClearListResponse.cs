using CSPS.Data.DBO;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class GetStageClearListResponse : GenericResponseParams
    {
        public List<CombinedStageClearInfo> StageClearList { get; set; }
        public bool IsOpenAwakenDungeon { get; set; }
    }
}