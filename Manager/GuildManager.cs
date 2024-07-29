using CSPS.Data.DBO;
using System;

namespace CSPS.Manager
{
    public class GuildManager
    {
        public static GuildInfo GetGuildInfoByUserID(int userID, AbstractDataProvider provider)
        {
            var guild = provider.ExecuteQuery<GuildInfo>($@"
                SELECT g.guild_grade, g.battle_score, g.guild_uid, g.guild_withdraw_reservation, g.guild_withdraw_time
                FROM guilds g
                INNER JOIN guild_users gu
                ON g.guild_uid = gu.guild_uid
                INNER JOIN game_users u
                ON gu.user_id = u.user_id
                WHERE u.user_id = {provider.Parameter};"
            , userID);

            if (guild.Count == 0) return new();
            return guild[0];
        }
    }
}