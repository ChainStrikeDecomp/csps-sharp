using CSPS.Data.DBO;
using System;

namespace CSPS.Manager
{
    public class ExpeditionManager
    {
        public static async Task<int> GetPendingRewardCount(long userID, AbstractDataProvider provider)
        {
            // TODO: expeditions are a black box for now.
            return 0;
        }
    }
}