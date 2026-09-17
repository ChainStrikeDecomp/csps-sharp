using CSPS.Data.DBO;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class BattleManager
    {
        public static List<ObjectBuffInfo> GetObjectBuffsByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<ObjectBuffInfo>($"SELECT * FROM object_buffs WHERE user_id = {provider.Parameter}", userID);
        }

        public static void CreateObjectBuff(long userID, int buffID, AbstractDataProvider provider)
        {
            provider.Insert("object_buffs", new ObjectBuffInfo() { ID = buffID, Level = 1, UserID = userID });
        }

        public static List<BattleSeasonInfo> GetActiveBattleSeasons(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            return provider.ExecuteQuery<BattleSeasonInfo>($"SELECT * FROM battle_seasons WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", timestamp, timestamp);
        }

        public static List<BattleDeckInfo> GetBattleDecksByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<BattleDeckInfo>($"SELECT * FROM battle_decks WHERE user_id = {provider.Parameter}", userID);
        }
    }
}