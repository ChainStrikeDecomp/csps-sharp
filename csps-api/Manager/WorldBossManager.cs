using CSPS.Chat;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Shared;

namespace CSPS.Manager
{
    public class WorldBossManager
    {
        public static async Task UpdateSeason(AbstractDataProvider provider)
        {
            // close any seasons which are completed but do not have rewards granted.
            var completeSeasons = await GetIncompleteSeasons(provider);
            foreach(var season in completeSeasons)
            {
                var nextStepTime = season.EndTime;
                await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.CLOSED}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, season.ID);

                // insert reward tracking rows for each user
                await provider.ExecuteQueryNoResult($@"
                    INSERT INTO world_boss_rewards (season_id, user_id, reward_type, calculate_damage, calculate_rank, reward_state)
                    SELECT season_id, user_id, boss_id AS reward_type, best_damage AS calculate_damage, rank AS calculate_rank, false AS reward_state
                    FROM world_boss_damage_rank
                    WHERE season_id = {provider.Parameter}", season.ID);
                await provider.ExecuteQueryNoResult($@"
                    INSERT INTO world_boss_rewards (season_id, user_id, reward_type, calculate_damage, calculate_rank, reward_state)
                    SELECT season_id, user_id, 0 AS reward_type, total_damage AS calculate_damage, rank AS calculate_rank, false AS reward_state
                    FROM world_boss_season_rank
                    WHERE season_id = {provider.Parameter}", season.ID);
            }

            // this is responsible for progressing main seasons.
            var mainSeason = await GetMainSeason(provider);
            if (mainSeason == null)
            {
                await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.CLOSED}");
                mainSeason = await provider.Insert("world_boss_seasons", new WorldBossMainSeasonInfo()
                {
                    StartTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetThisWeekTimestamp()),
                    EndTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetNextWeekTimestamp()),
                    CurrentStep = WorldBossMainStep.PREPARE,
                    NextStepTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetThisWeekTimestamp() + (TimeSpan.TicksPerHour * 1))
                }, new[] { "id" });
            }

            var timestamp = CSPSUtil.GetShortTimestamp();
            if (mainSeason != null && mainSeason.NextStepTime < timestamp)
            {
                // PREPARE -> OPEN_BOSS1
                if (mainSeason.CurrentStep == WorldBossMainStep.PREPARE)
                {
                    var nextStepTime = mainSeason.StartTime + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerDay * 2);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.OPEN_BOSS1}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);
                }
                // OPEN_BOSS1 -> CLOSE_BOSS1
                if (mainSeason.CurrentStep == WorldBossMainStep.OPEN_BOSS1)
                {
                    var nextStepTime = mainSeason.StartTime + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerDay * 2 + TimeSpan.TicksPerHour * 1);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.CLOSE_BOSS1}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);
                }

                // CLOSE_BOSS1 -> OPEN_BOSS2
                if (mainSeason.CurrentStep == WorldBossMainStep.CLOSE_BOSS1)
                {
                    var nextStepTime = mainSeason.StartTime + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerDay * 4);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.OPEN_BOSS2}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);
                }
                // OPEN_BOSS2 -> CLOSE_BOSS2
                if (mainSeason.CurrentStep == WorldBossMainStep.OPEN_BOSS2)
                {
                    var nextStepTime = mainSeason.StartTime + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerDay * 4 + TimeSpan.TicksPerHour * 1);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.CLOSE_BOSS2}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);
                }

                // CLOSE_BOSS2 -> OPEN_BOSS3
                if (mainSeason.CurrentStep == WorldBossMainStep.CLOSE_BOSS2)
                {
                    var nextStepTime = mainSeason.StartTime + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerDay * 6);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.OPEN_BOSS3}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);
                }
                // OPEN_BOSS3 -> CLOSE_BOSS3
                if (mainSeason.CurrentStep == WorldBossMainStep.OPEN_BOSS3)
                {
                    var nextStepTime = mainSeason.StartTime + CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerDay * 6 + TimeSpan.TicksPerHour * 1);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.CLOSE_BOSS3}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);
                }

                // CLOSE_BOSS3 -> OPEN_ALLBOSS
                if (mainSeason.CurrentStep == WorldBossMainStep.CLOSE_BOSS3)
                {
                    var nextStepTime = mainSeason.EndTime - CSPSUtil.ToShortTimestamp(TimeSpan.TicksPerHour * 1);
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.OPEN_ALLBOSS}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);
                }

                // OPEN_ALLBOSS -> CLOSED
                if (mainSeason.CurrentStep == WorldBossMainStep.OPEN_ALLBOSS)
                {
                    var nextStepTime = mainSeason.EndTime;
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_seasons SET current_step = {(int)WorldBossMainStep.CLOSED}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, mainSeason.ID);

                    // insert reward tracking rows for each user
                    await provider.ExecuteQueryNoResult($@"
                    INSERT INTO world_boss_rewards (season_id, user_id, reward_type, calculate_damage, calculate_rank, reward_state)
                    SELECT season_id, user_id, boss_id AS reward_type, best_damage AS calculate_damage, rank AS calculate_rank, false AS reward_state
                    FROM world_boss_damage_rank
                    WHERE season_id = {provider.Parameter}", mainSeason.ID);
                    await provider.ExecuteQueryNoResult($@"
                    INSERT INTO world_boss_rewards (season_id, user_id, reward_type, calculate_damage, calculate_rank, reward_state)
                    SELECT season_id, user_id, 0 AS reward_type, total_damage AS calculate_damage, rank AS calculate_rank, false AS reward_state
                    FROM world_boss_season_rank
                    WHERE season_id = {provider.Parameter}", mainSeason.ID);
                }
            }
        }

        public static async Task UpdateAttackSeason(AbstractDataProvider provider)
        {
            // close any seasons which are completed but do not have rewards granted.
            var completeSeasons = await GetIncompleteAttackSeasons(provider);
            foreach (var season in completeSeasons)
            {
                var nextStepTime = season.EndTime;
                await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET current_step = {(int)WorldBossAttackStep.CLOSED}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, season.Id);

                await CreateAttackRewards(season.LastUserId, season.Id, provider);
            }

            // this is responsible for progressing attack seasons.
            var attackSeason = await GetAttackSeason(provider);
            if (attackSeason == null)
            {
                await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET current_step = {(int)WorldBossAttackStep.CLOSED}");
                // there is a SMALL chance to create an attack season every minute that one is not active.
                // we want ~3 attack seasons per week. 1/3000 chance by default
                var chance = Random.Shared.Next(0, GameConstants.WORLD_BOSS_ATTACK_RATE);
                if (chance == 1)
                {
                    // attack season lasts a random amount between 8 and 18 hours.
                    var duration = Random.Shared.Next(8, 19);
                    var start = CSPSUtil.GetShortTimestamp();
                    var targetBoss = CSPSUtil.GetRandomItem(CSVManager.WorldBossAttack, x => 1);
                    attackSeason = await provider.Insert("world_boss_attacks", new WorldBossAttackSeasonInfo()
                    {
                        StartTime = start,
                        EndTime = start + (TimeSpan.SecondsPerHour * duration),
                        IconTime = start + (TimeSpan.SecondsPerHour * duration) + (1 * TimeSpan.SecondsPerHour),
                        CurrentStep = WorldBossAttackStep.PREPARE,
                        BossId = targetBoss.attackBossID,
                        NextStepTime = start + TimeSpan.SecondsPerHour,
                        Damage = 0,
                        LastUserId = 0,
                        BossHp = (int)Math.Pow(2, (25 - targetBoss.difficulty)), // TODO: compute this somehow from previous performance?
                    }, new[] { "id" });
                }
            }

            var timestamp = CSPSUtil.GetShortTimestamp();
            if (attackSeason != null && attackSeason.NextStepTime < timestamp)
            {
                // PREPARE -> OPEN_BOSS
                if (attackSeason.CurrentStep == WorldBossAttackStep.PREPARE)
                {
                    var nextStepTime = attackSeason.EndTime;
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET current_step = {(int)WorldBossAttackStep.OPEN_BOSS}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, attackSeason.Id);

                    await APIService.SendAcquire(new()
                    {
                        Message = "alarm",
                        ChatType = CHAT_TYPE.ACQUIRE,
                        AcquireType = CHAT_ACQUIRE_TYPE.WorldBoss_Attack_Start
                    });
                }

                // OPEN_BOSS -> CLOSING
                if (attackSeason.CurrentStep == WorldBossAttackStep.OPEN_BOSS)
                {
                    var nextStepTime = attackSeason.IconTime;
                    await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET current_step = {(int)WorldBossAttackStep.CLOSING}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, attackSeason.Id);

                    await CreateAttackRewards(0, attackSeason.Id, provider);
                }
            }

            if (attackSeason != null && attackSeason.CurrentStep == WorldBossAttackStep.DIE_BOSS)
            {
                var nextStepTime = attackSeason.EndTime;
                await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET current_step = {(int)WorldBossAttackStep.CLOSING}, next_step_time = {provider.Parameter} WHERE id = {provider.Parameter}", nextStepTime, attackSeason.Id);

                await CreateAttackRewards(attackSeason.LastUserId, attackSeason.Id, provider);
            }
        }

        public static async Task CreateAttackRewards(long lastUserID, int seasonID, AbstractDataProvider provider)
        {
            try 
            {
                // insert reward tracking rows for each user
                await provider.ExecuteQueryNoResult($@"
                        INSERT INTO world_boss_attack_rewards (season_id, user_id, reward_type, calculate_score, calculate_rank, reward_state)
                        SELECT season_id, user_id, 1 AS reward_type, total_damage AS calculate_score, rank AS calculate_rank, false AS reward_state
                        FROM world_boss_attack_damage_rank
                        WHERE season_id = {provider.Parameter}", seasonID);
    
                await provider.ExecuteQueryNoResult($@"
                        INSERT INTO world_boss_attack_rewards (season_id, user_id, reward_type, calculate_score, calculate_rank, reward_state)
                        SELECT season_id, user_id, 2 AS reward_type, join_count AS calculate_score, rank AS calculate_rank, false AS reward_state
                        FROM world_boss_attack_join_rank
                        WHERE season_id = {provider.Parameter}", seasonID);
    
                if (lastUserID != 0)
                {
                    await provider.ExecuteQueryNoResult($@"
                        INSERT INTO world_boss_attack_rewards (season_id, user_id, reward_type, calculate_score, calculate_rank, reward_state)
                        VALUES ({provider.Parameter}, {provider.Parameter}, 3, 0, 0, false)", seasonID, lastUserID);
    
                    var userDetail = await UserManager.GetGameUserByUserID(lastUserID, provider);
                    await APIService.SendAcquire(new()
                    {
                        Message = "alarm",
                        ChatType = CHAT_TYPE.ACQUIRE,
                        AcquireType = CHAT_ACQUIRE_TYPE.WorldBoss_Attack_LastAttack,
                        UserID = lastUserID,
                        Nickname = userDetail.Nickname
                    });
                }
                else
                {
                    await APIService.SendAcquire(new()
                    {
                        Message = "alarm",
                        ChatType = CHAT_TYPE.ACQUIRE,
                        AcquireType = CHAT_ACQUIRE_TYPE.WorldBoss_Attack_Fail
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while creating world boss rewards: {ex}");
            }
        }

        public static async Task<WorldBossMainSeasonInfo?> GetMainSeason(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            var result = await provider.ExecuteQuery<WorldBossMainSeasonInfo>($"SELECT * FROM world_boss_seasons WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", timestamp, timestamp);

            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<WorldBossMainSeasonInfo>> GetIncompleteSeasons(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            return await provider.ExecuteQuery<WorldBossMainSeasonInfo>($"SELECT * FROM world_boss_seasons WHERE end_time < {provider.Parameter} AND current_step != {(int)WorldBossMainStep.CLOSED} AND current_step != {(int)WorldBossMainStep.CLOSING}", timestamp);
        }

        public static async Task<WorldBossAttackSeasonInfo?> GetAttackSeason(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            var result = await provider.ExecuteQuery<WorldBossAttackSeasonInfo>($"SELECT * FROM world_boss_attacks WHERE start_time <= {provider.Parameter} AND icon_time >= {provider.Parameter}", timestamp, timestamp);

            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<WorldBossAttackSeasonInfo>> GetIncompleteAttackSeasons(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            return await provider.ExecuteQuery<WorldBossAttackSeasonInfo>($"SELECT * FROM world_boss_attacks WHERE icon_time < {provider.Parameter} AND current_step != {(int)WorldBossAttackStep.CLOSED} AND current_step != {(int)WorldBossAttackStep.CLOSING}", timestamp);
        }

        public static async Task<WorldBossAttackSeasonInfo?> GetAttackSeason(int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossAttackSeasonInfo>($"SELECT * FROM world_boss_attacks WHERE id = {provider.Parameter}", seasonID);

            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<WorldBossBanInfo>> GetBanList(int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossBanInfo>($"SELECT * FROM world_boss_bans WHERE season_id = {provider.Parameter}", seasonID);
            return result;
        }

        public static async Task<WorldBossSeasonRankInfo?> GetSeasonRecord(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossSeasonRankInfo>($"SELECT * FROM world_boss_season_rank WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);

            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<WorldBossSeasonRankUserInfo>> GetFriendRankLeaderboard(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossSeasonRankUserInfo>($@"
            SELECT world_boss_season_rank.season_id, world_boss_season_rank.user_id, world_boss_season_rank.rank, world_boss_season_rank.total_damage AS best_season_damage,
            game_users.nickname, guilds.guild_name
            FROM world_boss_season_rank 
            INNER JOIN game_users ON game_users.user_id = world_boss_season_rank.user_id
            INNER JOIN friend_requests ON (game_users.user_id = friend_requests.sender_id OR game_users.user_id = friend_requests.receiver_id)
            LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
            LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
            WHERE season_id = {provider.Parameter}
            AND game_users.user_id = {provider.Parameter}
            AND friend_requests.is_accepted = true
            ORDER BY rank DESC LIMIT 100", userID, seasonID);
            return result;
        }

        public static async Task<List<WorldBossSeasonRankUserInfo>> GetSeasonRankLeaderboard(int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossSeasonRankUserInfo>($@"
            SELECT world_boss_season_rank.season_id, world_boss_season_rank.user_id, world_boss_season_rank.rank, world_boss_season_rank.total_damage AS best_season_damage,
            game_users.nickname, guilds.guild_name
            FROM world_boss_season_rank 
            INNER JOIN game_users ON game_users.user_id = world_boss_season_rank.user_id
            LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
            LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
            WHERE season_id = {provider.Parameter} 
            ORDER BY rank DESC LIMIT 100", seasonID);
            return result;
        }

        public static async Task<List<WorldBossDamageRankInfo>> GetSeasonBossRank(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossDamageRankInfo>($"SELECT * FROM world_boss_damage_rank WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            return result;
        }

        public static async Task<WorldBossAttackDamageRankInfo?> GetSeasonAttackRank(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossAttackDamageRankInfo>($"SELECT * FROM world_boss_attack_damage_rank WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task EnsureSeasonAttackRecord(long userID, int seasonID, AbstractDataProvider provider)
        {
            if (await GetSeasonAttackRecord(userID, seasonID, provider) == null)
            {
                await provider.Insert<WorldBossAttackDamageInfo>("world_boss_attack_damage", new()
                {
                    SeasonID = seasonID,
                    UserID = userID,
                    BestDamage = 0,
                    TotalDamage = 0,
                    JoinCount = 0
                });
            }
        }

        public static async Task<WorldBossAttackDamageInfo?> GetSeasonAttackRecord(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossAttackDamageInfo>($"SELECT * FROM world_boss_attack_damage WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<WorldBossAttackJoinRankInfo?> GetSeasonJoinRank(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossAttackJoinRankInfo>($"SELECT * FROM world_boss_attack_join_rank WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<WorldBossDamageRankUserInfo>> GetSeasonBossRankLeaderboard(int seasonID, int bossID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossDamageRankUserInfo>($@"
            SELECT world_boss_damage_rank.boss_id, world_boss_damage_rank.season_id, world_boss_damage_rank.user_id, world_boss_damage_rank.rank, world_boss_damage_rank.best_damage,
            game_users.nickname, guilds.guild_name
            FROM world_boss_damage_rank 
            INNER JOIN game_users ON game_users.user_id = world_boss_damage_rank.user_id
            LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
            LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
            WHERE boss_id = {provider.Parameter} 
            AND season_id = {provider.Parameter} 
            ORDER BY rank DESC LIMIT 100", bossID, seasonID);
            return result;
        }

        public static async Task<List<WorldBossAttackDamageRankPlayerInfo>> GetSeasonAttackRankLeaderboard(int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossAttackDamageRankPlayerInfo>($@"
            SELECT world_boss_attack_damage_rank.season_id, world_boss_attack_damage_rank.user_id, world_boss_attack_damage_rank.rank, world_boss_attack_damage_rank.total_damage,
            game_users.nickname, guilds.guild_name
            FROM world_boss_attack_damage_rank 
            INNER JOIN game_users ON game_users.user_id = world_boss_attack_damage_rank.user_id
            LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
            LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
            WHERE season_id = {provider.Parameter} 
            ORDER BY rank DESC LIMIT 100", seasonID);
            return result;
        }

        public static async Task<List<WorldBossAttackJoinRankPlayerInfo>> GetSeasonJoinRankLeaderboard(int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossAttackJoinRankPlayerInfo>($@"
            SELECT world_boss_attack_join_rank.season_id, world_boss_attack_join_rank.user_id, world_boss_attack_join_rank.rank, world_boss_attack_join_rank.join_count,
            game_users.nickname, guilds.guild_name
            FROM world_boss_attack_join_rank 
            INNER JOIN game_users ON game_users.user_id = world_boss_attack_join_rank.user_id
            LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
            LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
            WHERE season_id = {provider.Parameter} 
            ORDER BY rank DESC LIMIT 100", seasonID);
            return result;
        }

        public static async Task<WorldBossDamageInfo?> GetSeasonBossRecord(long userID, int seasonID, int bossID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossDamageInfo>($"SELECT * FROM world_boss_damage WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND boss_id = {provider.Parameter}", userID, seasonID, bossID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<WorldBossDamageRankInfo?> GetSeasonBossRank(long userID, int seasonID, int bossID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossDamageRankInfo>($"SELECT * FROM world_boss_damage_rank WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND boss_id = {provider.Parameter}", userID, seasonID, bossID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<WorldBossDamageRankInfo?> GetBestSeasonBossRank(long userID, int bossID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossDamageRankInfo>($@"
                SELECT * FROM world_boss_damage_rank 
                WHERE user_id = {provider.Parameter} AND boss_id = {provider.Parameter}
                AND best_damage = (
                    SELECT MAX(best_damage) FROM world_boss_damage_rank
                    WHERE user_id = {provider.Parameter} AND boss_id = {provider.Parameter}
                )", userID, bossID, userID, bossID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<DBMax> GetBestBossDamage(long userID, int bossID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<DBMax>($"SELECT MAX(best_damage) FROM world_boss_damage WHERE user_id = {provider.Parameter} AND boss_id = {provider.Parameter}", userID, bossID);
            return result[0];
        }

        public static async Task UpdateCharacterStats(long userID, int seasonID, int bossID, string dungeonKey, WorldBossDeckObj character, AbstractDataProvider provider)
        {
            if (await GetCharacterStats(userID, seasonID, bossID, dungeonKey, character.CharID, provider) == null)
            {
                await provider.Insert("world_boss_char_stats", new WorldBossCharacterStatInfo()
                {
                    UserID = userID,
                    SeasonID = seasonID,
                    BossID = bossID,
                    DungeonKey = dungeonKey,
                    CharID = character.CharID,
                    Damage = character.ToDamage,
                    Assist = character.Assist,
                    Heal = character.Heal,
                    Costume = character.CostumeID,
                    Level = character.Level
                });
            }
            else
            {
                await provider.ExecuteQueryNoResult($@"
                UPDATE world_boss_char_stats
                SET damage = {provider.Parameter}, assist = {provider.Parameter}, heal = {provider.Parameter}, costume = {provider.Parameter}, level = {provider.Parameter}
                WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND boss_id = {provider.Parameter} AND dungeon_key = {provider.Parameter} AND char_id = {provider.Parameter}
                ", character.ToDamage, character.Assist, character.Heal, character.CostumeID, character.Level, userID, seasonID, bossID, dungeonKey, character.CharID);
            }
        }

        public static async Task<WorldBossCharacterStatInfo?> GetCharacterStats(long userID, int seasonID, int bossID, string dungeonKey, int charID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossCharacterStatInfo>($"SELECT * FROM world_boss_char_stats WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND boss_id = {provider.Parameter} AND dungeon_key = {provider.Parameter} AND char_id = {provider.Parameter}", userID, seasonID, bossID, dungeonKey, charID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<List<WorldBossCharacterStatAggregate>> GetCharacterStats(long userID, int seasonID, int bossID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<WorldBossCharacterStatAggregate>($@"
            SELECT *
            FROM world_boss_char_stats
            WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND boss_id = {provider.Parameter}
            AND dungeon_key = (
                SELECT dungeon_key
                FROM world_boss_char_stat_agg
                WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND boss_id = {provider.Parameter}
                ORDER BY damage DESC
                LIMIT 1
            )", userID, seasonID, bossID, userID, seasonID, bossID);
        }

        public static async Task<List<WorldBossCharacterStatAggregate>> GetBestCharacterStats(long userID, int bossID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<WorldBossCharacterStatAggregate>($@"
            SELECT *
            FROM world_boss_char_stats
            WHERE user_id = {provider.Parameter} AND boss_id = {provider.Parameter}
            AND dungeon_key = (
                SELECT dungeon_key
                FROM world_boss_char_stat_agg
                WHERE user_id = {provider.Parameter} AND boss_id = {provider.Parameter}
                ORDER BY damage DESC
                LIMIT 1
            )", userID, bossID, userID, bossID);
        }

        public static async Task<WorldBossDamageInfo> AddSeasonBossDamage(long userID, int seasonID, int bossID, long damage, AbstractDataProvider provider)
        {
            var existingDamage = await GetSeasonBossRecord(userID, seasonID, bossID, provider);
            if (existingDamage == null)
            {
                existingDamage = await provider.Insert("world_boss_damage", new WorldBossDamageInfo()
                {
                    UserID = userID,
                    SeasonID = seasonID,
                    BossID = bossID,
                    BestDamage = 0
                });
            }

            var bestDamage = Math.Max(existingDamage.BestDamage, damage);
            await provider.ExecuteQueryNoResult($"UPDATE world_boss_damage SET best_damage = {provider.Parameter} WHERE season_id = {provider.Parameter} AND user_id = {provider.Parameter} AND boss_id = {provider.Parameter}", bestDamage, seasonID, userID, bossID);

            existingDamage.BestDamage = bestDamage;
            return existingDamage;
        }

        public static async Task<List<WorldBossDamageRankObj>> GetNearbyRank(int seasonID, int bossID, int minRank, int maxRank, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossDamageRankObj>($@"
            SELECT world_boss_damage_rank.rank, world_boss_damage_rank.best_damage AS damage, game_users.nickname
            FROM world_boss_damage_rank 
            INNER JOIN game_users ON game_users.user_id = world_boss_damage_rank.user_id
            WHERE season_id = {provider.Parameter}
            AND boss_id = {provider.Parameter}
            AND rank >= {provider.Parameter}
            AND rank <= {provider.Parameter}
            ORDER BY rank DESC LIMIT 10", seasonID, bossID, minRank, maxRank);
            return result;
        }

        public static async Task<List<WorldBossAttackPlayerRankObj>> GetNearbyAttackRank(int seasonID, int minRank, int maxRank, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossAttackPlayerRankObj>($@"
            SELECT world_boss_attack_damage_rank.rank AS ""index"", world_boss_attack_damage_rank.total_damage AS score, game_users.nickname
            FROM world_boss_attack_damage_rank 
            INNER JOIN game_users ON game_users.user_id = world_boss_attack_damage_rank.user_id
            WHERE season_id = {provider.Parameter}
            AND rank >= {provider.Parameter}
            AND rank <= {provider.Parameter}
            ORDER BY rank DESC LIMIT 10", seasonID, minRank, maxRank);
            return result;
        }

        public static async Task<List<WorldBossRewardInfo>> GetSeasonRewards(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<WorldBossRewardInfo>($"SELECT * FROM world_boss_rewards WHERE user_id = {provider.Parameter} AND reward_state = false", userID);
        }

        public static async Task CompleteSeasonRewards(long userID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE world_boss_rewards SET reward_state = true WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task<List<DungeonRankingAggregate>> GetWorldBossClearStats(int seasonID, int bossID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<DungeonRankingAggregate>($"SELECT char_id AS character_id, COUNT(*) AS count FROM world_boss_char_stats WHERE season_id = {provider.Parameter} AND boss_id = {provider.Parameter} GROUP BY char_id", seasonID, bossID);
        }

        public static async Task AddPlayerTurnDamage(long userID, int seasonID, long damage, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE world_boss_attack_damage SET total_damage = total_damage + {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", damage, userID, seasonID);
            await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET damage = damage + {provider.Parameter} WHERE id = {provider.Parameter}", damage, seasonID);
            // POTENTIALLY update last_user_id and current_step
            await provider.ExecuteQueryNoResult($"UPDATE world_boss_attacks SET last_user_id = {provider.Parameter}, current_step = {(int)WorldBossAttackStep.DIE_BOSS} WHERE id = {provider.Parameter} AND last_user_id = 0 AND damage > boss_hp", userID, seasonID);
        }

        public static async Task AddPlayerParticipation(long userID, int seasonID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE world_boss_attack_damage SET join_count = join_count + 1 WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
        }

        public static async Task<WorldBossPurchaseInfo?> GetGoodsPurchases(long userID, int seasonID, WorldBossPurchaseType type, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<WorldBossPurchaseInfo>($"SELECT * FROM world_boss_purchases WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND purchase_type = {provider.Parameter}", userID, seasonID, type);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task AddGoodsPurchase(long userID, int seasonID, WorldBossPurchaseType type, AbstractDataProvider provider)
        {
            if (await GetGoodsPurchases(userID, seasonID, type, provider) == null)
            {
                await provider.Insert("world_boss_purchases", new WorldBossPurchaseInfo()
                {
                    UserID = userID,
                    SeasonID = seasonID,
                    PurchaseCount = 1,
                    PurchaseType = type
                });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE world_boss_purchases SET purchase_count = purchase_count + 1 WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND purchase_type = {provider.Parameter}", userID, seasonID, type);
            }
        }

        public static async Task<List<WorldBossAttackRewardInfo>> GetPendingBattleRewards(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<WorldBossAttackRewardInfo>($"SELECT * FROM world_boss_attack_rewards WHERE user_id = {provider.Parameter} AND reward_state = false", userID);
        }

        public static async Task CompletePendingBattleRewards(long userID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE world_boss_attack_rewards SET reward_state = true WHERE user_id = {provider.Parameter}", userID);
        }
    }
}
