using CSPS.Data.DBO;

namespace CSPS
{
    public class Upgrader
    {
        public static async Task UpgradeDatabase(AbstractDataProvider _provider)
        {
            await DoSingleUpgrade(_provider, "AddServerPatchTable", AddServerPatchTable(_provider));
            await DoSingleUpgrade(_provider, "AddServerConfigTable", AddServerConfigTable(_provider));

            await DoSingleUpgrade(_provider, "AddHiveUsersTable", AddHiveUsersTable(_provider));
            await DoSingleUpgrade(_provider, "AddGameUsersTable", AddGameUsersTable(_provider));

            await DoSingleUpgrade(_provider, "AddGuildTable", AddGuildTable(_provider));
            await DoSingleUpgrade(_provider, "AddGuildUserTable", AddGuildUserTable(_provider));

            await DoSingleUpgrade(_provider, "AddCharacterTable", AddCharacterTable(_provider));

            await DoSingleUpgrade(_provider, "AddDungeonLimitTable", AddDungeonLimitTable(_provider));
            await DoSingleUpgrade(_provider, "AddDailyDungeonTable", AddDailyDungeonTable(_provider));

            await DoSingleUpgrade(_provider, "AddNexusTable", AddNexusTable(_provider));
            await DoSingleUpgrade(_provider, "AddNexusBuffsTable", AddNexusBuffsTable(_provider));

            await DoSingleUpgrade(_provider, "AddObjectBuffsTable", AddObjectBuffsTable(_provider));

            await DoSingleUpgrade(_provider, "AddItemsTable", AddItemsTable(_provider));

            await DoSingleUpgrade(_provider, "AddEquipmentTable", AddEquipmentTable(_provider));
            await DoSingleUpgrade(_provider, "AddEquipmentSubsTable", AddEquipmentSubsTable(_provider));
            await DoSingleUpgrade(_provider, "AddCharacterEquipmentTable", AddCharacterEquipmentTable(_provider));

            await DoSingleUpgrade(_provider, "AddCostumesTable", AddCostumesTable(_provider));
            await DoSingleUpgrade(_provider, "AddCharacterCostumesTable", AddCharacterCostumesTable(_provider));

            await DoSingleUpgrade(_provider, "AddBackgroundsTable", AddBackgroundsTable(_provider));

            await DoSingleUpgrade(_provider, "AddTutorialTable", AddTutorialTable(_provider));
            await DoSingleUpgrade(_provider, "AddQuestTable", AddQuestTable(_provider));

            await DoSingleUpgrade(_provider, "AddSummonDataTable", AddSummonDataTable(_provider));
            await DoSingleUpgrade(_provider, "AddFreeSummonTable", AddFreeSummonTable(_provider));

            await DoSingleUpgrade(_provider, "AddChapterRewardTable", AddChapterRewardTable(_provider));
            await DoSingleUpgrade(_provider, "AddDifficultyRewardTable", AddDifficultyRewardTable(_provider));

            await DoSingleUpgrade(_provider, "AddBattleSeasonTable", AddBattleSeasonTable(_provider));

            await DoSingleUpgrade(_provider, "AddGoodsTable", AddGoodsTable(_provider));

            await DoSingleUpgrade(_provider, "AddStageProgressTable", AddStageProgressTable(_provider));
            await DoSingleUpgrade(_provider, "AddStageClearTable", AddStageClearTable(_provider));

            await DoSingleUpgrade(_provider, "AddChatServerTable", AddChatServerTable(_provider));

            await DoSingleUpgrade(_provider, "AddCharacterCollectionTable", AddCharacterCollectionTable(_provider));
            await DoSingleUpgrade(_provider, "AddCollectionRewardTable", AddCollectionRewardTable(_provider));

            await DoSingleUpgrade(_provider, "AddBattleDeckTable", AddBattleDeckTable(_provider));
            await DoSingleUpgrade(_provider, "AddBattleDeckLocationsTable", AddBattleDeckPlacementsTable(_provider));

            await DoSingleUpgrade(_provider, "AddPlayerGuardianMissionTable", AddPlayerGuardianMissionTable(_provider));
            await DoSingleUpgrade(_provider, "AddPlayerGuardianMissionCompletionTable", AddPlayerGuardianMissionCompletionTable(_provider));
            await DoSingleUpgrade(_provider, "AddPlayerSpecialMissionCompletionTable", AddPlayerSpecialMissionCompletionTable(_provider));
            await DoSingleUpgrade(_provider, "AddPlayerSpecialMissionProgressTable", AddPlayerSpecialMissionProgressTable(_provider));
            await DoSingleUpgrade(_provider, "AddPlayerDailyQuestCompletionTable", AddPlayerDailyQuestCompletionTable(_provider));

            await DoSingleUpgrade(_provider, "AddFriendRequestsTable", AddFriendRequestsTable(_provider));
            await DoSingleUpgrade(_provider, "AddFriendDataTable", AddFriendDataTable(_provider));

            await DoSingleUpgrade(_provider, "AddPlayerSpecialAttendanceTable", AddPlayerSpecialAttendanceTable(_provider));
            await DoSingleUpgrade(_provider, "AddPlayerAttendanceTable", AddPlayerAttendanceTable(_provider));

            await DoSingleUpgrade(_provider, "AddPlayerMagicShopTable", AddPlayerMagicShopTable(_provider));
            await DoSingleUpgrade(_provider, "AddPlayerMagicShopSlotsTable", AddPlayerMagicShopSlotsTable(_provider));
            await DoSingleUpgrade(_provider, "AddPlayerMagicShopEquipmentTable", AddPlayerMagicShopEquipmentTable(_provider));
            await DoSingleUpgrade(_provider, "AddPlayerBoostsTable", AddPlayerBoostsTable(_provider));

            await DoSingleUpgrade(_provider, "AddPlayerShopPurchaseTable", AddPlayerShopPurchaseTable(_provider));

            await DoSingleUpgrade(_provider, "AddServerHotTimeEventTable", AddServerHotTimeEventTable(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossSeasonTable", AddWorldBossSeasonTable(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossBansTable", AddWorldBossBansTable(_provider));

            await DoSingleUpgrade(_provider, "AddPlayerMailTable", AddPlayerMailTable(_provider));

            await DoSingleUpgrade(_provider, "AddCronusSeasonTable", AddCronusSeasonTable(_provider));
            await DoSingleUpgrade(_provider, "AddCronusProgressTable", AddCronusProgressTable(_provider));
            await DoSingleUpgrade(_provider, "AddCronusHiddenStageTable", AddCronusHiddenStageTable(_provider));
            await DoSingleUpgrade(_provider, "AddCronusCreditTable", AddCronusCreditTable(_provider));
            await DoSingleUpgrade(_provider, "AddCronusTrackingTable", AddCronusTrackingTable(_provider));
            await DoSingleUpgrade(_provider, "AddCronusHiddenTrackingTable", AddCronusHiddenTrackingTable(_provider));

            await DoSingleUpgrade(_provider, "AddDungeonTrackingTable", AddDungeonTrackingTable(_provider));

            await DoSingleUpgrade(_provider, "AddPvPBattleProgressTable", AddPvPBattleProgressTable(_provider));
            await DoSingleUpgrade(_provider, "AddPvPBattleLogTable", AddPvPBattleLogTable(_provider));
            await DoSingleUpgrade(_provider, "AddPvPBattleCharacterLogTable", AddPvPBattleCharacterLogTable(_provider));
            await DoSingleUpgrade(_provider, "AddPvPBattleStatsTable", AddPvPBattleStatsTable(_provider));

            await DoSingleUpgrade(_provider, "AddPvPBattleRankView", AddPvPBattleRankView(_provider));

            await DoSingleUpgrade(_provider, "AddCollectionPostsTable", AddCollectionPostsTable(_provider));
            await DoSingleUpgrade(_provider, "AddCollectionLikesTable", AddCollectionLikesTable(_provider));
            await DoSingleUpgrade(_provider, "AddCollectionGradesTable", AddCollectionGradesTable(_provider));
            await DoSingleUpgrade(_provider, "AddCollectionPostsLikesView", AddCollectionPostsLikesView(_provider));
            await DoSingleUpgrade(_provider, "AddCollectionPostsRanksView", AddCollectionPostsRanksView(_provider));

            await DoSingleUpgrade(_provider, "RemoveCharacterBattleDeckColumns", RemoveCharacterBattleDeckColumns(_provider));
            await DoSingleUpgrade(_provider, "AddRankResetTable", AddRankResetTable(_provider));

            await DoSingleUpgrade(_provider, "AddAwakenDungeonColumn", AddAwakenDungeonColumn(_provider));

            await DoSingleUpgrade(_provider, "AddEventProgressTable", AddEventProgressTable(_provider));
            await DoSingleUpgrade(_provider, "AddEventQuestsTable", AddEventQuestsTable(_provider));
            await DoSingleUpgrade(_provider, "AddEventTrackingTable", AddEventTrackingTable(_provider));
            await DoSingleUpgrade(_provider, "AddEventExtraDataTable", AddEventExtraDataTable(_provider));

            await DoSingleUpgrade(_provider, "DropWorldBossSeasonTable", DropWorldBossSeasonTable(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossMainSeasonTable", AddWorldBossMainSeasonTable(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossAttackSeasonTable", AddWorldBossAttackSeasonTable(_provider));

            await DoSingleUpgrade(_provider, "AddWorldBossMainDamageTable", AddWorldBossMainDamageTable(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossMainSeasonRankView", AddWorldBossMainSeasonRankView(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossMainDamageRankView", AddWorldBossMainDamageRankView(_provider));

            await DoSingleUpgrade(_provider, "AddWorldBossCharStatsTable", AddWorldBossCharStatsTable(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossCharStatsView", AddWorldBossCharStatsView(_provider));

            await DoSingleUpgrade(_provider, "AddWorldBossRewardsTable", AddWorldBossRewardsTable(_provider));
            await DoSingleUpgrade(_provider, "AddPvPBattleRewardsTable", AddPvPBattleRewardsTable(_provider));

            await DoSingleUpgrade(_provider, "AddWorldBossAttackDamageTable", AddWorldBossAttackDamageTable(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossAttackDamageRankView", AddWorldBossAttackDamageRankView(_provider));

            await DoSingleUpgrade(_provider, "AddWorldBossAttackDamageJoinColumn", AddWorldBossAttackDamageJoinColumn(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossAttackJoinRankView", AddWorldBossAttackJoinRankView(_provider));

            await DoSingleUpgrade(_provider, "AddWorldBossPurchasesTable", AddWorldBossPurchasesTable(_provider));
            await DoSingleUpgrade(_provider, "AddWorldBossAttackRewardsTable", AddWorldBossAttackRewardsTable(_provider));

            await DoSingleUpgrade(_provider, "RecreateWorldBossBansTable", AddWorldBossBansTable(_provider));
        }

        private static async Task DoSingleUpgrade(AbstractDataProvider provider, string upgradeName, List<AbstractDataProvider.DataQuery> queries)
        {
            await using var _provider = await provider.StartTransaction();

            try
            {
                var upgradeState = await _provider.ExecuteQuery<UpgradeState>($"SELECT * FROM upgrades WHERE upgrade_name = {_provider.Parameter};", upgradeName);
                if (upgradeState.Count != 0)
                {
                    return;
                }

                queries.Add(new()
                {
                    query = $"INSERT INTO upgrades VALUES ({_provider.Parameter});",
                    args = new object[] { upgradeName }
                });
                await _provider.ExecuteQueryBatch(queries);

                await _provider.Commit();
            }
            catch (Exception)
            {
                await _provider.Rollback();
                throw;
            }

            Console.WriteLine($"Successfully applied upgrade {upgradeName}.");
        }

        #region Upgrades

        public static List<AbstractDataProvider.DataQuery> AddServerPatchTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $"CREATE TABLE server_patch (id {_provider.AutoIncrement}, patch_version TEXT, cdn_url TEXT);",
                args = new object[] { }
            },
            new()
            {
                query = $"INSERT INTO server_patch (patch_version, cdn_url) VALUES ('r1.0.1', 'https://csps-dev-bundles.s3.amazonaws.com');",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddServerConfigTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $"CREATE TABLE server_config (id {_provider.AutoIncrement}, config_name TEXT, config_value TEXT);",
                args = new object[] { }
            },
            new()
            {
                query = $@"
INSERT INTO server_config (config_name, config_value) 
VALUES 
('auth_url', 'http://localhost:8080/Auth'),
('promotion_url', 'http://localhost:8080/Promotion'),
('service_url', 'http://localhost:8080/Game/gateway.php'),
('cdn_url', 'http://localhost:8080/Bundles'),
('report_url', 'http://localhost:8080/Report'),
('chat_web_url', 'http://localhost:8080/Chat');",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddHiveUsersTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE hive_users 
                    (player_id {_provider.AutoIncrement}, channel TEXT, channel_id TEXT, channel_did TEXT, hub_picture TEXT, country TEXT, 
                    network_type INTEGER, device_model TEXT, os_version TEXT, game_index TEXT, app_version TEXT, patch_version TEXT,
                    server_version TEXT, device_language TEXT, game_language TEXT, is_emulator INTEGER, is_repackaged INTEGER, funnels TEXT, provider_id TEXT,
                    update_time BIGINT, insert_time BIGINT);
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
                    (user_id {_provider.AutoIncrement}, hive_id INTEGER, nickname TEXT, exp INTEGER, level INTEGER, acting_cnt INTEGER, world_boss_max_point INTEGER, char_slot_cnt INTEGER,
                    equipment_slot_cnt INTEGER, relic_slot_cnt INTEGER, costume_slot_cnt INTEGER, representative INTEGER, representative_id INTEGER, representative_costume_id INTEGER,
                    last_login_time BIGINT,
                    {_provider.ForeignKey("game_users", "hive_id", "hive_users", "player_id")},
                    {_provider.Unique("game_users", "hive_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddGuildTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE guilds
                    (guild_uid {_provider.AutoIncrement}, guild_name TEXT, guild_grade INTEGER, battle_score INTEGER, guild_withdraw_reservation INTEGER,
                    guild_withdraw_time BIGINT, guild_owner INTEGER, introduction TEXT, notice TEXT, mark_1 INTEGER, mark_2 INTEGER, mark_3 INTEGER, mark_4 INTEGER,
                    max_member INTEGER, gb_auto_attend INTEGER, join_type INTEGER,
                    {_provider.ForeignKey("guilds", "guild_owner", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddGuildUserTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE guild_users
                    (user_id INTEGER, guild_uid INTEGER, guild_attendance INTEGER, blue_sword INTEGER, red_sword INTEGER,
                    {_provider.PrimaryKey("guild_users", "user_id")},
                    {_provider.ForeignKey("guild_users", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("guild_users", "guild_uid", "guilds", "guild_uid")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCharacterTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE characters
                    (owner_id INTEGER, uid {_provider.AutoIncrement}, id INTEGER, level INTEGER, type INTEGER, experience INTEGER,
                    upgrade_state INTEGER, battle_deck INTEGER, guild_battle_deck INTEGER, skill_1_level INTEGER, skill_2_level INTEGER, skill_3_level INTEGER,
                    skill_4_level INTEGER, skill_5_level INTEGER, skill_6_level INTEGER, skill_7_level INTEGER, leader_skill_level INTEGER,
                    locked BOOLEAN, enchant_experience INTEGER, enchant_level INTEGER, died_in_cronus BOOLEAN, died_in_cronus_hard BOOLEAN, died_in_guild BOOLEAN,
                    last_dungeon_use BIGINT, lobby_assignment INTEGER, stat_type INTEGER, expedition_state INTEGER, transcendence_level INTEGER,
                    get_api_code INTEGER, insert_time BIGINT,
                    {_provider.ForeignKey("characters", "owner_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddDungeonLimitTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE dungeon_limits
                    (user_id INTEGER, limit_id INTEGER, entry_count INTEGER, purchase_count INTEGER, reset_time BIGINT,
                    {_provider.PrimaryKey("dungeon_limits", "user_id", "limit_id")},
                    {_provider.ForeignKey("dungeon_limits", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddDailyDungeonTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE daily_dungeon
                    (user_id INTEGER, win_count INTEGER, received_reward BOOLEAN, update_time BIGINT,
                    {_provider.PrimaryKey("daily_dungeon", "user_id")},
                    {_provider.ForeignKey("daily_dungeon", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddNexusTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE nexus
                    (owner_id INTEGER, uid {_provider.AutoIncrement}, id INTEGER, attack_level INTEGER, defense_level INTEGER,
                    hp_level INTEGER, critical_rate_level INTEGER, critical_damage_rate_level INTEGER,
                    spell_resistance_rate_level INTEGER, skill_1_level INTEGER, skill_2_level INTEGER, skill_3_level INTEGER,
                    skill_4_level INTEGER, skill_5_level INTEGER, skill_6_level INTEGER, skill_7_level INTEGER,
                    {_provider.ForeignKey("nexus", "owner_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddNexusBuffsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE nexus_buffs
                    (nexus_uid INTEGER, id INTEGER, level INTEGER,
                    {_provider.PrimaryKey("nexus_buffs", "nexus_uid", "id")},
                    {_provider.ForeignKey("nexus_buffs", "nexus_uid", "nexus", "uid")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddObjectBuffsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE object_buffs
                    (user_id INTEGER, id INTEGER, level INTEGER,
                    {_provider.PrimaryKey("object_buffs", "user_id", "id")},
                    {_provider.ForeignKey("object_buffs", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddItemsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE items
                    (user_id INTEGER, item_id INTEGER, count INTEGER,
                    {_provider.PrimaryKey("items", "user_id", "item_id")},
                    {_provider.ForeignKey("items", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddEquipmentTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE equipment
                    (owner_id INTEGER, uid {_provider.AutoIncrement}, id INTEGER, type INTEGER, grade INTEGER, level INTEGER,
                    main_opt_type INTEGER, main_opt_value INTEGER, prefix_opt_type INTEGER, prefix_opt_value INTEGER,
                    locked INTEGER, enchant_correction INTEGER, get_api_code INTEGER, insert_time BIGINT,
                    {_provider.ForeignKey("equipment", "owner_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddEquipmentSubsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE equipment_subs
                    (equipment_uid INTEGER, slot INTEGER, opt_type INTEGER, opt_value INTEGER,
                    {_provider.PrimaryKey("equipment_subs", "equipment_uid", "slot")},
                    {_provider.ForeignKey("equipment_subs", "equipment_uid", "equipment", "uid")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCharacterEquipmentTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE character_equipment
                    (character_id INTEGER, equipment_id INTEGER, slot INTEGER,
                    {_provider.PrimaryKey("character_equipment", "character_id", "equipment_id", "slot")},
                    {_provider.ForeignKey("character_equipment", "character_id", "characters", "uid")},
                    {_provider.ForeignKey("character_equipment", "equipment_id", "equipment", "uid")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCostumesTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE costumes
                    (owner_id INTEGER, uid {_provider.AutoIncrement}, id INTEGER, stat_type INTEGER,
                    change_count INTEGER, visible INTEGER, locked BOOLEAN, insert_time BIGINT,
                    {_provider.ForeignKey("costumes", "owner_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCharacterCostumesTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE character_costume
                    (character_id INTEGER, costume_id INTEGER,
                    {_provider.PrimaryKey("character_costume", "character_id")},
                    {_provider.ForeignKey("character_costume", "character_id", "characters", "uid")},
                    {_provider.ForeignKey("character_costume", "costume_id", "costumes", "uid")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddBackgroundsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE backgrounds
                    (owner_id INTEGER, uid {_provider.AutoIncrement}, id INTEGER, in_use BOOLEAN, insert_time BIGINT,
                    {_provider.ForeignKey("backgrounds", "owner_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddTutorialTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE tutorials
                    (user_id INTEGER, tutorial_id INTEGER, order_id INTEGER,
                    {_provider.PrimaryKey("tutorials", "user_id", "tutorial_id", "order_id")},
                    {_provider.ForeignKey("tutorials", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddQuestTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE quests
                    (user_id INTEGER, id INTEGER, type INTEGER, progress INTEGER, received_reward BOOLEAN, insert_time BIGINT,
                    {_provider.PrimaryKey("quests", "user_id", "id")},
                    {_provider.ForeignKey("quests", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddSummonDataTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE summon_data
                    (user_id INTEGER, summon_point INTEGER, fivestar_select_point INTEGER, legendary_combination_select_point INTEGER,
                    {_provider.PrimaryKey("summon_points", "user_id")},
                    {_provider.ForeignKey("summon_points", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddFreeSummonTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE free_summon
                    (user_id INTEGER, summon_id INTEGER, next_free_summon_time BIGINT,
                    {_provider.PrimaryKey("summon_points", "user_id", "summon_id")},
                    {_provider.ForeignKey("summon_points", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddChapterRewardTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE chapter_rewards
                    (user_id INTEGER, dungeon_chapter_id INTEGER, rank_count INTEGER, reward_package_id INTEGER, insert_time BIGINT,
                    {_provider.PrimaryKey("chapter_rewards", "user_id", "dungeon_chapter_id", "rank_count")},
                    {_provider.ForeignKey("chapter_rewards", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddDifficultyRewardTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE difficulty_rewards
                    (user_id INTEGER, difficulty INTEGER, insert_time BIGINT,
                    {_provider.PrimaryKey("difficulty_rewards", "user_id", "difficulty")},
                    {_provider.ForeignKey("difficulty_rewards", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddBattleSeasonTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE battle_seasons
                    (idx {_provider.AutoIncrement}, id INTEGER, season INTEGER, start_time BIGINT, end_time BIGINT, is_reward INTEGER, next_step INTEGER);
                ",
                args = new object[] { }
            },
            new()
            {
                query = $@"
                    INSERT INTO battle_seasons(id, season, start_time, end_time, is_reward, next_step)
                    VALUES(2, 1, {_provider.Parameter}, {_provider.Parameter}, 0, -1);
                ",
                args = new object[] { 
                    CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthStartTimestamp()),
                    CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthEndTimestamp())
                }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddGoodsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE goods
                    (user_id INTEGER, gold INTEGER, gold_free INTEGER, elyon INTEGER, elyon_free INTEGER, pvp_ticket INTEGER, pve_ticket INTEGER,
                    normal_summon_ticket INTEGER, high_summon_ticket INTEGER, legend_summon_ticket INTEGER, challenge_ticket INTEGER, honor_point INTEGER,
                    friendship_point INTEGER, rook_summon_ticket INTEGER, bishop_summon_ticket INTEGER, king_summon_ticket INTEGER, knight_summon_ticket INTEGER,
                    queen_summon_ticket INTEGER, ancient_summon_ticket INTEGER, fourstar_summon_ticket INTEGER, fivestar_select_summon_ticket INTEGER,
                    fourstar_select_summon_ticket INTEGER, legendary_select_summon_ticket INTEGER, friend_pvp_ticket INTEGER, rune_point INTEGER,
                    mystery_key INTEGER, seal_of_moonlight INTEGER, seal_of_flame INTEGER, seal_of_aqua INTEGER, seal_of_plant INTEGER, seal_of_sun INTEGER,
                    guild_coin INTEGER, moria_piece INTEGER, energy_of_dimension INTEGER, energy_of_dimension_free INTEGER, dimension_energy_attack INTEGER,
                    piece_of_star INTEGER, soul_stone INTEGER, kirke_piece INTEGER, legend_moria_piece INTEGER, event_goods_type INTEGER, event_goods INTEGER,
                    basic_arena_reward_ticket INTEGER, event_arena_reward_ticket INTEGER, pvp_calculation_time BIGINT, pve_calculation_time BIGINT,
                    fpt_calculation_time BIGINT, basic_pvp_ticket_time BIGINT, event_pvp_ticket_time BIGINT, update_time BIGINT,
                    {_provider.PrimaryKey("goods", "user_id")},
                    {_provider.ForeignKey("goods", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddStageClearTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE stage_clear
                    (user_id INTEGER, stage_id INTEGER, best_turn_count INTEGER, best_clear_time INTEGER, clear_rank INTEGER, dungeon_unique_key TEXT,
                    {_provider.PrimaryKey("stage_clear", "user_id", "stage_id")},
                    {_provider.ForeignKey("stage_clear", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("stage_clear", "dungeon_unique_key", "stage_progress", "dungeon_unique_key")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddStageProgressTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE stage_progress
                    (dungeon_unique_key TEXT, user_id INTEGER, stage_id INTEGER, continue_count INTEGER, 
                    use_friend_char BOOLEAN, start_time BIGINT, end_time BIGINT,
                    {_provider.PrimaryKey("stage_progress", "dungeon_unique_key")},
                    {_provider.ForeignKey("stage_progress", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddChatServerTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE chat_server
                    (server_name TEXT, chat_server_url TEXT, chat_server_ip TEXT, chat_server_port TEXT,
                    {_provider.PrimaryKey("chat_server", "server_name")});
                ",
                args = new object[] { }
            },
            new()
            {
                query = $@"
                    INSERT INTO chat_server
                    VALUES('chainstrike', 'localhost', '127.0.0.1', '5554');
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCharacterCollectionTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE character_collection
                    (user_id INTEGER, id INTEGER,
                    {_provider.PrimaryKey("character_collection", "user_id", "id")},
                    {_provider.ForeignKey("character_collection", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCollectionRewardTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE collection_rewards
                    (user_id INTEGER, collection_id INTEGER,
                    {_provider.PrimaryKey("character_collection", "user_id", "collection_id")},
                    {_provider.ForeignKey("character_collection", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddBattleDeckTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE battle_decks
                    (deck_id {_provider.AutoIncrement}, deck_type INTEGER, user_id INTEGER, chapter_id INTEGER);
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddBattleDeckPlacementsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE battle_deck_placements
                    (deck_id INTEGER, character_id INTEGER, character_type INTEGER, x_location INTEGER, y_location INTEGER, is_leader BOOLEAN);
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerGuardianMissionTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE guardian_missions
                    (id {_provider.AutoIncrement}, user_id INTEGER, reward_id INTEGER, set_id INTEGER, current_day INTEGER, start_time BIGINT, end_time BIGINT, update_time BIGINT, current_points INTEGER, reward_received BOOLEAN,
                    {_provider.ForeignKey("battle_decks", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerGuardianMissionCompletionTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE guardian_mission_completion
                    (id INTEGER, mission_id INTEGER, set_id INTEGER, open_day INTEGER, progress INTEGER, reward_received BOOLEAN, update_time BIGINT,
                    {_provider.PrimaryKey("guardian_mission_completion", "id", "mission_id", "set_id", "open_day")},
                    {_provider.ForeignKey("guardian_mission_completion", "id", "guardian_missions", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerSpecialMissionCompletionTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE special_mission_completion
                    (user_id INTEGER, mission_id INTEGER, clear_value INTEGER,
                    {_provider.PrimaryKey("special_mission_completion", "user_id", "mission_id", "clear_value")},
                    {_provider.ForeignKey("special_mission_completion", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerSpecialMissionProgressTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE special_mission_progress
                    (user_id INTEGER, mission_id INTEGER, progress INTEGER,
                    {_provider.PrimaryKey("special_mission_completion", "user_id", "mission_id")},
                    {_provider.ForeignKey("special_mission_completion", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerDailyQuestCompletionTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE daily_quest_completion
                    (id {_provider.AutoIncrement}, user_id INTEGER, quest_id INTEGER, progress INTEGER, is_cleared BOOLEAN, insert_time BIGINT,
                    {_provider.ForeignKey("special_mission_completion", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddFriendRequestsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE friend_requests
                    (id {_provider.AutoIncrement}, sender_id INTEGER, receiver_id INTEGER, is_accepted BOOLEAN,
                    {_provider.ForeignKey("friend_requests", "sender_id", "game_users", "user_id")},
                    {_provider.ForeignKey("friend_requests", "receiver_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddFriendDataTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE friend_data
                    (source_id INTEGER, target_id INTEGER, last_send_time BIGINT, last_rep_time BIGINT,
                    {_provider.PrimaryKey("friend_data", "source_id", "target_id")},
                    {_provider.ForeignKey("friend_requests", "source_id", "game_users", "user_id")},
                    {_provider.ForeignKey("friend_requests", "target_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerSpecialAttendanceTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE special_attendance_rewards
                    (user_id INTEGER, attendance_day INTEGER, type_id INTEGER, reward_id INTEGER, start_time BIGINT, reward_received BOOLEAN, update_time BIGINT,
                    {_provider.PrimaryKey("special_attendance_rewards", "user_id", "attendance_day")},
                    {_provider.ForeignKey("special_attendance_rewards", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerAttendanceTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE attendance_rewards
                    (user_id INTEGER, day INTEGER, month INTEGER, year INTEGER, start_time BIGINT, reward_received BOOLEAN,
                    {_provider.PrimaryKey("attendance_rewards", "user_id", "day", "month", "year")},
                    {_provider.ForeignKey("attendance_rewards", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerMagicShopTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE magic_shop
                    (user_id INTEGER, slot_count INTEGER, update_time BIGINT, shop_level INTEGER,
                    {_provider.PrimaryKey("magic_shop", "user_id")},
                    {_provider.ForeignKey("magic_shop", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerMagicShopSlotsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE magic_shop_slots
                    (user_id INTEGER, slot_number INTEGER, reward_type INTEGER, reward_id INTEGER, reward_value INTEGER, purchased BOOLEAN,
                    {_provider.PrimaryKey("magic_shop_slots", "user_id", "slot_number")},
                    {_provider.ForeignKey("magic_shop_slots", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerMagicShopEquipmentTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE magic_shop_equipment
                    (user_id INTEGER, slot_number INTEGER, property_slot INTEGER, opt_type INTEGER, opt_value INTEGER,
                    {_provider.PrimaryKey("magic_shop_equipment", "user_id", "slot_number", "property_slot")},
                    {_provider.ForeignKey("magic_shop_equipment", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerBoostsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE player_boosts
                    (user_id INTEGER, boost_type INTEGER, start_time BIGINT, end_time BIGINT,
                    {_provider.PrimaryKey("player_boosts", "user_id", "boost_type")},
                    {_provider.ForeignKey("player_boosts", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerShopPurchaseTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE shop_purchases
                    (user_id INTEGER, shop_id INTEGER, purchase_count INTEGER, purchase_time BIGINT, renewal_time BIGINT,
                    {_provider.PrimaryKey("shop_purchases", "user_id", "shop_id")},
                    {_provider.ForeignKey("shop_purchases", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddServerHotTimeEventTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE server_hot_time_events
                    (id {_provider.AutoIncrement}, chapter_type INTEGER, event_type INTEGER, start_time BIGINT, end_time BIGINT);
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossSeasonTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_seasons
                    (id {_provider.AutoIncrement}, start_time BIGINT, end_time BIGINT, icon_time BIGINT, boss_id INTEGER, current_step INTEGER,
                     next_step_time BIGINT, boss_hp INTEGER, damage INTEGER, last_user_id INTEGER,
                    {_provider.ForeignKey("world_boss_seasons", "last_user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossBansTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_bans
                    (season_id INTEGER, ban_id INTEGER,
                    {_provider.ForeignKey("world_boss_bans", "season_id", "world_boss_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPlayerMailTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE player_mail
                    (id {_provider.AutoIncrement}, user_id INTEGER, description_id TEXT, message TEXT, item_id INTEGER, goods_type INTEGER,
                     count INTEGER, state INTEGER, sender_id INTEGER, mail_type INTEGER, limit_time BIGINT, shop_id INTEGER,
                    {_provider.ForeignKey("player_mail", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCronusSeasonTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE cronus_seasons
                    (id {_provider.AutoIncrement}, season INTEGER, start_time BIGINT, end_time BIGINT);
                ",
                args = new object[] { }
            },
            new()
            {
                query = $"INSERT INTO cronus_seasons (season, start_time, end_time) VALUES (1, {_provider.Parameter}, {_provider.Parameter});",
                args = new object[] { CSPSUtil.GetMonthStartTimestamp(), CSPSUtil.GetMonthEndTimestamp() }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCronusProgressTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE cronus_progress
                    (user_id INTEGER, season_id INTEGER, grade INTEGER, best_floor INTEGER, revive_count INTEGER, next_revive_time BIGINT,
                    {_provider.PrimaryKey("cronus_progress", "user_id", "season_id", "grade")},
                    {_provider.ForeignKey("cronus_progress", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("cronus_progress", "season_id", "cronus_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCronusHiddenStageTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE cronus_hidden_stages
                    (user_id INTEGER, season_id INTEGER, grade INTEGER, stage_id INTEGER, state INTEGER, 
                    max_wave INTEGER, entries INTEGER, best_time INTEGER, start_time BIGINT, end_time BIGINT,
                    {_provider.PrimaryKey("cronus_hidden_stages", "user_id", "season_id", "grade", "stage_id")},
                    {_provider.ForeignKey("cronus_hidden_stages", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("cronus_hidden_stages", "season_id", "cronus_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCronusCreditTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE cronus_credit
                    (season_id INTEGER, stage_id INTEGER, first_user INTEGER,
                    {_provider.PrimaryKey("cronus_hidden_stages", "season_id", "stage_id")},
                    {_provider.ForeignKey("cronus_hidden_stages", "first_user", "game_users", "user_id")},
                    {_provider.ForeignKey("cronus_hidden_stages", "season_id", "cronus_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCronusTrackingTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE cronus_tracking
                    (id {_provider.AutoIncrement}, user_id INTEGER, season_id INTEGER, character_id INTEGER, stage_id INTEGER,
                    {_provider.ForeignKey("cronus_tracking", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("cronus_tracking", "season_id", "cronus_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCronusHiddenTrackingTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE cronus_hidden_tracking
                    (user_id INTEGER, season_id INTEGER, grade INTEGER, stage_id INTEGER, unlock_id INTEGER,
                    {_provider.PrimaryKey("cronus_hidden_tracking", "user_id", "season_id", "grade", "stage_id", "unlock_id")},
                    {_provider.ForeignKey("cronus_hidden_tracking", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("cronus_hidden_tracking", "season_id", "cronus_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddDungeonTrackingTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE dungeon_tracking
                    (id {_provider.AutoIncrement}, user_id INTEGER, character_id INTEGER, stage_id INTEGER,
                    {_provider.ForeignKey("cronus_tracking", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPvPBattleProgressTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE pvp_battle_progress
                    (user_id INTEGER, season_id INTEGER, score INTEGER, consecutive_wins INTEGER, daily_wins INTEGER, win_reset_time BIGINT, list_reset_time BIGINT, daily_reset_time BIGINT,
                    {_provider.PrimaryKey("pvp_battle_rank", "user_id", "season_id")},
                    {_provider.ForeignKey("pvp_battle_rank", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("pvp_battle_rank", "season_id", "battle_seasons", "idx")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPvPBattleLogTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE pvp_battle_log
                    (log_id {_provider.AutoIncrement}, season_id INTEGER, offense_id INTEGER, defense_id INTEGER, offense_score INTEGER, defense_score INTEGER, winner_id INTEGER, revenge_points INTEGER,
                    {_provider.ForeignKey("pvp_battle_log", "offense_id", "game_users", "user_id")},
                    {_provider.ForeignKey("pvp_battle_log", "defense_id", "game_users", "user_id")},
                    {_provider.ForeignKey("pvp_battle_log", "season_id", "battle_seasons", "idx")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPvPBattleCharacterLogTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE pvp_battle_character_log
                    (log_id INTEGER, user_id INTEGER, character_slot INTEGER, character_id INTEGER, level INTEGER, costume INTEGER,
                    {_provider.PrimaryKey("pvp_battle_character_log", "log_id", "user_id", "character_slot")},
                    {_provider.ForeignKey("pvp_battle_character_log", "log_id", "pvp_battle_log", "log_id")},
                    {_provider.ForeignKey("pvp_battle_character_log", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPvPBattleStatsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE pvp_battle_stats
                    (user_id INTEGER, season_id INTEGER, type INTEGER, starting_score INTEGER, win_count INTEGER, lose_count INTEGER,
                    nexus_wins INTEGER, nexus_losses INTEGER, enemies_killed INTEGER, armies_killed INTEGER, honor_gained INTEGER, score_gained INTEGER,
                    {_provider.PrimaryKey("pvp_battle_stats", "user_id", "season_id", "type")},
                    {_provider.ForeignKey("pvp_battle_stats", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("pvp_battle_stats", "season_id", "battle_seasons", "idx")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPvPBattleRankView(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE VIEW pvp_battle_rank AS
                    SELECT RANK() OVER(PARTITION BY season_id ORDER BY score DESC) AS rank, user_id, season_id
                    FROM pvp_battle_progress;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCollectionPostsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE collection_posts
                    (post_id {_provider.AutoIncrement}, user_id INTEGER, character_id INTEGER, group_id INTEGER, range_id INTEGER, comment TEXT, insert_time BIGINT,
                    {_provider.ForeignKey("collection_posts", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCollectionGradesTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE collection_grades
                    (user_id INTEGER, group_id INTEGER, range_id INTEGER, grade INTEGER,
                    {_provider.PrimaryKey("collection_grades", "user_id", "group_id", "range_id")},
                    {_provider.ForeignKey("collection_grades", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCollectionLikesTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE collection_likes
                    (post_id INTEGER, user_id INTEGER, is_liked BOOLEAN,
                    {_provider.PrimaryKey("collection_likes", "post_id", "user_id")},
                    {_provider.ForeignKey("collection_likes", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("collection_likes", "post_id", "collection_posts", "post_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCollectionPostsLikesView(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE VIEW collection_posts_likes_count AS
                    SELECT COUNT(*) AS like_count, post_id
                    FROM collection_likes
                    GROUP BY post_id
                    ORDER BY like_count DESC;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddCollectionPostsRanksView(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE VIEW collection_posts_likes_rank AS
                    SELECT RANK() OVER(ORDER BY like_count DESC) AS rank, post_id
                    FROM collection_posts_likes_count;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> RemoveCharacterBattleDeckColumns(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    ALTER TABLE characters DROP COLUMN battle_deck;
                ",
                args = new object[] { }
            },
            new()
            {
                query = $@"
                    ALTER TABLE characters DROP COLUMN guild_battle_deck;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddRankResetTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE util_rank_reset
                    (id {_provider.AutoIncrement}, min_score INTEGER, max_score INTEGER, reset_score INTEGER);
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddAwakenDungeonColumn(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    ALTER TABLE game_users ADD COLUMN awaken_dungeon_open BOOLEAN DEFAULT true;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddEventProgressTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE event_progress
                    (user_id INTEGER, event_id INTEGER, point_id INTEGER, point_count INTEGER, total_point_count INTEGER, update_time BIGINT,
                    {_provider.PrimaryKey("event_progress", "user_id", "event_id", "point_id")},
                    {_provider.ForeignKey("event_progress", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddEventQuestsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE event_quests
                    (user_id INTEGER, event_id INTEGER, quest_id INTEGER, progress INTEGER,
                    {_provider.PrimaryKey("event_quests", "user_id", "event_id", "quest_id")},
                    {_provider.ForeignKey("event_quests", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddEventTrackingTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE event_tracking
                    (user_id INTEGER, event_id INTEGER, claim_id INTEGER, claim_count INTEGER,
                    {_provider.PrimaryKey("event_tracking", "user_id", "event_id", "claim_id")},
                    {_provider.ForeignKey("event_tracking", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddEventExtraDataTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE event_extra_data
                    (user_id INTEGER, event_id INTEGER, tracking_id INTEGER, data_key TEXT, data_value TEXT,
                    {_provider.PrimaryKey("event_extra_data", "user_id", "event_id", "tracking_id", "data_key")},
                    {_provider.ForeignKey("event_extra_data", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> DropWorldBossSeasonTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    DROP TABLE world_boss_bans;
                ",
                args = new object[] { }
            },
            new()
            {
                query = $@"
                    DROP TABLE world_boss_seasons;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossMainSeasonTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_seasons
                    (id {_provider.AutoIncrement}, start_time BIGINT, end_time BIGINT, current_step INTEGER, next_step_time BIGINT);
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossAttackSeasonTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_attacks
                    (id {_provider.AutoIncrement}, start_time BIGINT, end_time BIGINT, icon_time BIGINT, boss_id INTEGER, current_step INTEGER,
                     next_step_time BIGINT, boss_hp INTEGER, damage INTEGER, last_user_id INTEGER);
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossMainDamageTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_damage
                    (season_id INTEGER, user_id BIGINT, boss_id INTEGER, best_damage BIGINT,
                    {_provider.PrimaryKey("world_boss_damage", "season_id", "user_id", "boss_id")},
                    {_provider.ForeignKey("world_boss_damage", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("world_boss_damage", "season_id", "world_boss_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossMainSeasonRankView(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE VIEW world_boss_season_rank AS
                    SELECT RANK() OVER(PARTITION BY season_id ORDER BY total_damage DESC) AS rank, user_id, season_id, total_damage
                    FROM (
                        SELECT user_id, season_id, SUM(best_damage) AS total_damage
                        FROM world_boss_damage
                        GROUP BY user_id, season_id
                    ) world_boss_damage;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossMainDamageRankView(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE VIEW world_boss_damage_rank AS
                    SELECT RANK() OVER(PARTITION BY season_id, boss_id ORDER BY best_damage DESC) AS rank, user_id, season_id, boss_id, best_damage
                    FROM world_boss_damage;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossCharStatsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_char_stats
                    (season_id INTEGER, user_id BIGINT, boss_id INTEGER, dungeon_key TEXT, char_id INTEGER, level INTEGER, damage INTEGER, assist INTEGER, heal INTEGER, costume INTEGER,
                    {_provider.PrimaryKey("world_boss_char_stats", "season_id", "user_id", "boss_id", "dungeon_key", "char_id")},
                    {_provider.ForeignKey("world_boss_char_stats", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("world_boss_char_stats", "season_id", "world_boss_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossCharStatsView(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE VIEW world_boss_char_stat_agg AS
                    SELECT SUM(damage) AS damage, user_id, season_id, boss_id, dungeon_key
                    FROM world_boss_char_stats
                    GROUP BY user_id, season_id, boss_id, dungeon_key;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossRewardsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_rewards
                    (season_id INTEGER, user_id BIGINT, reward_type INTEGER, calculate_damage BIGINT, calculate_rank INTEGER, reward_state BOOLEAN,
                    {_provider.PrimaryKey("world_boss_rewards", "season_id", "user_id", "reward_type")},
                    {_provider.ForeignKey("world_boss_rewards", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("world_boss_rewards", "season_id", "world_boss_seasons", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddPvPBattleRewardsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE pvp_battle_rewards
                    (season_id INTEGER, user_id BIGINT, calculate_score INTEGER, calculate_rank INTEGER, reward_state BOOLEAN,
                    {_provider.PrimaryKey("pvp_battle_rewards", "season_id", "user_id")},
                    {_provider.ForeignKey("pvp_battle_rewards", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("pvp_battle_rewards", "season_id", "battle_seasons", "idx")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossAttackDamageTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_attack_damage
                    (season_id INTEGER, user_id BIGINT, best_damage BIGINT, total_damage BIGINT,
                    {_provider.PrimaryKey("world_boss_attack_damage", "season_id", "user_id")},
                    {_provider.ForeignKey("world_boss_attack_damage", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("world_boss_attack_damage", "season_id", "world_boss_attacks", "id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossAttackDamageRankView(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE VIEW world_boss_attack_damage_rank AS
                    SELECT RANK() OVER(PARTITION BY season_id ORDER BY total_damage DESC) AS rank, user_id, season_id, total_damage
                    FROM world_boss_attack_damage;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossAttackDamageJoinColumn(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    ALTER TABLE world_boss_attack_damage ADD COLUMN join_count INTEGER DEFAULT 0;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossAttackJoinRankView(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE VIEW world_boss_attack_join_rank AS
                    SELECT RANK() OVER(PARTITION BY season_id ORDER BY join_count DESC) AS rank, user_id, season_id, join_count
                    FROM world_boss_attack_damage;
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossPurchasesTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_purchases
                    (user_id BIGINT, season_id INTEGER, purchase_type INTEGER, purchase_count INTEGER,
                    {_provider.PrimaryKey("world_boss_purchases", "user_id", "season_id", "purchase_type")},
                    {_provider.ForeignKey("world_boss_purchases", "user_id", "game_users", "user_id")});
                ",
                args = new object[] { }
            }
        };

        public static List<AbstractDataProvider.DataQuery> AddWorldBossAttackRewardsTable(AbstractDataProvider _provider) => new()
        {
            new()
            {
                query = $@"
                    CREATE TABLE world_boss_attack_rewards
                    (season_id INTEGER, user_id BIGINT, reward_type INTEGER, calculate_score BIGINT, calculate_rank INTEGER, reward_state BOOLEAN,
                    {_provider.PrimaryKey("world_boss_attack_rewards", "season_id", "user_id", "reward_type")},
                    {_provider.ForeignKey("world_boss_attack_rewards", "user_id", "game_users", "user_id")},
                    {_provider.ForeignKey("world_boss_attack_rewards", "season_id", "world_boss_attacks", "id")});
                ",
                args = new object[] { }
            }
        };

        #endregion
    }
}