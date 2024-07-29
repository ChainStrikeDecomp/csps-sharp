using CSPS.Data.DBO;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using System;

namespace CSPS.Manager
{
    public class UserManager
    {
        public static void CreateOrUpdateHiveUser(HiveUserInfo userInfo, AbstractDataProvider provider)
        {
            var hiveUserCount = provider.ExecuteQuery<HiveUserInfo>($"SELECT * FROM hive_users WHERE player_id = {provider.Parameter}", userInfo.PlayerID);

            if (hiveUserCount.Count == 0)
            {
                // create new hive user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                provider.ExecuteQueryNoResult($@"
                    INSERT INTO hive_users 
                    (player_id, channel, channel_id, channel_did, hub_picture, country, network_type, 
                    device_model, os_version, game_index, app_version, patch_version, server_version, 
                    device_language, game_language, is_emulator, is_repackaged, funnels, update_time, insert_time)
                    VALUES
                    ({provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter},
                    {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter},
                    {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter});
                ", userInfo.PlayerID, userInfo.Channel, userInfo.ChannelID, userInfo.ChannelDID, userInfo.HubPicture, userInfo.Country, userInfo.NetworkType,
                   userInfo.DeviceModel, userInfo.OsVersion, userInfo.GameIndex, userInfo.AppVersion, userInfo.PatchVersion, userInfo.ServerVersion,
                   userInfo.DeviceLanguage, userInfo.GameLanguage, userInfo.IsEmulator, 0, "", timestamp, timestamp);
            }
            else
            {
                // update timestamps on existing hive user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                provider.ExecuteQueryNoResult($"UPDATE hive_users SET update_time = {provider.Parameter}, hub_picture = {provider.Parameter}, app_version = {provider.Parameter}, patch_version = {provider.Parameter} where player_id = {provider.Parameter}",
                timestamp, userInfo.HubPicture, userInfo.AppVersion, userInfo.PatchVersion, userInfo.PlayerID);
            }
        }

        public static void CreateOrUpdateGameUser(HiveUserInfo hiveInfo, AbstractDataProvider provider)
        {
            var gameUserInfo = provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE hive_id = {provider.Parameter}", hiveInfo.PlayerID);

            if (gameUserInfo.Count == 0)
            {
                // create new game user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                provider.ExecuteQueryNoResult($@"
                    INSERT INTO game_users 
                    (hive_id, nickname, exp, level, acting_cnt, world_boss_max_point, char_slot_cnt,
                    equipment_slot_cnt, relic_slot_cnt, costume_slot_cnt, representative, representative_id, representative_costume_id,
                    last_login_time)
                    VALUES
                    ({provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter},
                    {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter}, {provider.Parameter},
                    {provider.Parameter});
                ", hiveInfo.PlayerID, "", 0, 1, 0, 0, 100, 600, 200, 200, 1, 158043, 0, timestamp);
            }
            else
            {
                // update timestamps on existing game user
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                provider.ExecuteQueryNoResult($"UPDATE game_users SET last_login_time = {provider.Parameter} where hive_id = {provider.Parameter}",
                timestamp, hiveInfo.PlayerID);
            }
        }

        public static HiveUserInfo GetHiveUser(int hiveUserID, AbstractDataProvider provider)
        {
            var user = provider.ExecuteQuery<HiveUserInfo>($"SELECT * FROM hive_users WHERE player_id = {provider.Parameter}", hiveUserID);
            if (user.Count != 1) throw new Exception($"Could not identify hive user with ID {hiveUserID}, {user.Count} matching records found");
            return user[0];
        }

        public static GameUserInfo GetGameUserByHiveID(int hiveUserID, AbstractDataProvider provider)
        {
            var user = provider.ExecuteQuery<GameUserInfo>($"SELECT * FROM game_users WHERE hive_id = {provider.Parameter}", hiveUserID);
            if (user.Count != 1) throw new Exception($"Could not identify hive user with ID {hiveUserID}, {user.Count} matching records found");
            return user[0];
        }
    }
}