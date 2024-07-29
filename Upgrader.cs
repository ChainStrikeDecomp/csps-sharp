using CSPS.Data.DBO;
using System.Collections.Generic;
using System;

namespace CSPS
{
    public class Upgrader
    {
        public static void UpgradeDatabase(AbstractDataProvider _provider)
        {
            DoSingleUpgrade(_provider, "AddServerPatchTable", AddServerPatchTable(_provider));
            DoSingleUpgrade(_provider, "AddServerConfigTable", AddServerConfigTable(_provider));

            DoSingleUpgrade(_provider, "AddHiveUsersTable", AddHiveUsersTable(_provider));
            DoSingleUpgrade(_provider, "AddGameUsersTable", AddGameUsersTable(_provider));
        }

        private static void DoSingleUpgrade(AbstractDataProvider _provider, string upgradeName, List<AbstractDataProvider.DataQuery> queries)
        {
            var upgradeState = _provider.ExecuteQuery<UpgradeState>($"SELECT * FROM upgrades WHERE upgrade_name = {_provider.Parameter};", upgradeName);
            if (upgradeState.Count != 0)
            {
                Console.WriteLine($"Skipping upgrade {upgradeName} as it has already been applied.");
                return;
            }

            queries.Add(new()
            {
                query = $"INSERT INTO upgrades VALUES ({_provider.Parameter});",
                args = new object[] { upgradeName }
            });
            _provider.ExecuteQueryBatch(queries);
        }

        #region Upgrades

        public static List<AbstractDataProvider.DataQuery> AddServerPatchTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $"CREATE TABLE server_patch (id {_provider.AutoIncrement}, patch_version STRING, cdn_url STRING);",
                args = new object[] { }
            },
            new()
            {
                query = $"INSERT INTO server_patch (patch_version, cdn_url) VALUES ('r1.0.0', 'https://csps-dev-bundles.s3.amazonaws.com');",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddServerConfigTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $"CREATE TABLE server_config (id {_provider.AutoIncrement}, config_name STRING, config_value STRING);",
                args = new object[] { }
            },
            new()
            {
                query = $"INSERT INTO server_config (config_name, config_value) VALUES ('auth_url', 'https://fakehive.cspserver.com');",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddHiveUsersTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE hive_users 
                    (player_id INTEGER PRIMARY KEY, channel STRING, channel_id STRING, channel_did STRING, hub_picture STRING, country STRING, 
                    network_type INTEGER, device_model STRING, os_version STRING, game_index STRING, app_version STRING, patch_version STRING,
                    server_version STRING, device_language STRING, game_language STRING, is_emulator INTEGER, is_repackaged INTEGER, funnels STRING,
                    update_time INTEGER, insert_time INTEGER);
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddGameUsersTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE game_users
                    (user_id {_provider.AutoIncrement}, hive_id INTEGER, nickname STRING, exp INTEGER, level INTEGER, acting_cnt INTEGER, world_boss_max_point INTEGER, char_slot_cnt INTEGER,
                    equipment_slot_cnt INTEGER, relic_slot_cnt INTEGER, costume_slot_cnt INTEGER, representative INTEGER, representative_id INTEGER, representative_costume_id INTEGER,
                    last_login_time INTEGER,
                    {_provider.ForeignKey("game_users", "hive_id", "hive_users", "player_id")},
                    {_provider.Unique("game_users", "hive_id")});
                ",
                args = new object[] { }
            }
        };

        #endregion
    }
}