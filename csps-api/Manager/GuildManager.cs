using CSPS.Data.DBO;
using System;

namespace CSPS.Manager
{
    public class GuildManager
    {
        public static async Task<GuildInfo> GetGuildInfoByUserID(long userID, AbstractDataProvider provider)
        {
            var guild = await provider.ExecuteQuery<GuildInfo>($@"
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

        public static async Task<GuildMembershipInfo> GetGuildMemberInfo(long userID, AbstractDataProvider provider)
        {
            var guild = await provider.ExecuteQuery<GuildMembershipInfo>($"SELECT * FROM guild_users WHERE user_id = {provider.Parameter}", userID);
            if (guild.Count == 0)
            {
                return new() { UserId = userID };
            }
            return guild[0];
        }

        public static async Task<int> GetPendingGuildRequestCount(long userID, AbstractDataProvider provider)
        {
            // TODO: don't currently know if this is user's pending requests to join, or pending requests on a guild the user is an owner of!
            return 0;
        }
    }
}