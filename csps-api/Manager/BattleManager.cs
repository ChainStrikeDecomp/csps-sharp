using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using GenHTTP.Api.Protocol;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CSPS.Manager
{
    public class BattleManager
    {
        public static async Task<List<ObjectBuffInfo>> GetObjectBuffsByUserID(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<ObjectBuffInfo>($"SELECT * FROM object_buffs WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task CreateObjectBuff(long userID, int buffID, AbstractDataProvider provider)
        {
            await provider.Insert("object_buffs", new ObjectBuffInfo() { ID = buffID, Level = 1, UserID = userID });
        }

        public static async Task CreateNewSeason(AbstractDataProvider provider)
        {
            var current = (await GetActiveBattleSeasons(provider)).FirstOrDefault(x => x.ID == 2);
            if (current == null)
            {
                // create a new season starting in 1 hour
                var season = await provider.Insert("battle_seasons", new BattleSeasonInfo()
                {
                    Season = 1,
                    StartTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetNextWeekTimestamp() - (TimeSpan.TicksPerDay * 7) + TimeSpan.TicksPerHour),
                    EndTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetNextWeekTimestamp())
                }, new string[] { "idx" });

                // truncate the reset table
                // this is awkward, needs to be handled differently in sqlite...
                if (provider is SQLiteDataProvider)
                    await provider.ExecuteQueryNoResult("DELETE FROM util_rank_reset");
                else
                    await provider.ExecuteQueryNoResult("TRUNCATE TABLE util_rank_reset");
                foreach (var rank in CSVManager.PvPGrades.Where(x => x.id == PVP_GRADE_TYPE.PVP))
                {
                    await provider.ExecuteQueryNoResult($"INSERT INTO util_rank_reset (min_score, max_score, reset_score) VALUES ({provider.Parameter}, {provider.Parameter}, {provider.Parameter})", rank.minScore, rank.maxScore, rank.resetScore);
                }

                // now create battle progress records for each player in bulk.
                // the next time they access the PVP page, the Ensure function will create other required info.
                var previousSeasons = await provider.ExecuteQuery<BattleSeasonInfo>($"SELECT * FROM battle_seasons WHERE idx != {provider.Parameter}", season.Idx);
                var lastSeasonIndex = previousSeasons.OrderByDescending(x => x.Idx).FirstOrDefault();

                if (lastSeasonIndex != null)
                {
                    await provider.ExecuteQueryNoResult($@"
                        INSERT INTO pvp_battle_progress (user_id, season_id, score, consecutive_wins, daily_wins, win_reset_time, list_reset_time, daily_reset_time)
                        SELECT pvp_battle_progress.user_id, {season.Idx} AS season_id, util_rank_reset.reset_score AS score,
                        0 AS consecutive_wins, 0 AS daily_wins, 0 AS win_reset_time, 0 AS list_reset_time, 0 AS daily_reset_time
                        FROM pvp_battle_progress
                        INNER JOIN util_rank_reset
                        ON pvp_battle_progress.score >= util_rank_reset.min_score AND pvp_battle_progress.score <= util_rank_reset.max_score
                        WHERE pvp_battle_progress.season_id = {provider.Parameter}", lastSeasonIndex.Idx);

                    // insert reward tracking rows for each user
                    await provider.ExecuteQueryNoResult($@"
                        INSERT INTO pvp_battle_rewards (season_id, user_id, calculate_score, calculate_rank, reward_state)
                        SELECT pvp_battle_progress.season_id, pvp_battle_progress.user_id, pvp_battle_progress.score AS calculate_score, pvp_battle_rank.rank AS calculate_rank, false AS reward_state
                        FROM pvp_battle_progress
                        INNER JOIN pvp_battle_rank ON pvp_battle_rank.season_id = pvp_battle_progress.season_id AND pvp_battle_rank.user_id = pvp_battle_progress.user_id
                        WHERE pvp_battle_progress.season_id = {provider.Parameter}", lastSeasonIndex.Idx);
                }
            }
        }

        public static async Task<List<BattleSeasonInfo>> GetActiveBattleSeasons(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            return await provider.ExecuteQuery<BattleSeasonInfo>($"SELECT * FROM battle_seasons WHERE end_time >= {provider.Parameter}", timestamp, timestamp);
        }

        public static async Task<List<BattleDeckInfo>> GetBattleDecks(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<BattleDeckInfo>($"SELECT * FROM battle_decks WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task<BattleDeckInfo?> GetDefenseBattleDeck(long userID, AbstractDataProvider provider)
        {
            return (await provider.ExecuteQuery<BattleDeckInfo>($"SELECT * FROM battle_decks WHERE user_id = {provider.Parameter} AND deck_type = {(int)BattleDeckType.PVP_DEFENSE}", userID)).FirstOrDefault();
        }

        public static async Task<List<BattleDeckInfo>> GetChapterBattleDeck(long userID, int chapterID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<BattleDeckInfo>($"SELECT * FROM battle_decks WHERE user_id = {provider.Parameter} AND deck_type = {(int)BattleDeckType.GAME_CHAPTER} AND chapter_id = {provider.Parameter}", userID, chapterID);
        }

        public static async Task ResetDefenseBattleDeck(long userID, AbstractDataProvider provider)
        {
            var currentDeck = await GetDefenseBattleDeck(userID, provider);
            if (currentDeck != null)
            {
                await provider.ExecuteQueryNoResult($"DELETE FROM battle_deck_placements WHERE deck_id = {provider.Parameter}", currentDeck.DeckID);
            }
            else
            {
                await provider.Insert("battle_decks", new BattleDeckInfo()
                {
                    UserID = userID,
                    DeckType = BattleDeckType.PVP_DEFENSE
                }, new[] { "deck_id" });
            }
        }

        public static async Task ResetChapterBattleDeck(long userID, int chapterID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($@"
DELETE FROM battle_deck_placements 
WHERE deck_id IN (
    SELECT deck_id 
    FROM battle_decks 
    WHERE user_id = {provider.Parameter}
    AND deck_type = {(int)BattleDeckType.GAME_CHAPTER}
    AND chapter_id = {provider.Parameter}
)", userID, chapterID);

            await provider.ExecuteQueryNoResult($"DELETE FROM battle_decks WHERE user_id = {provider.Parameter} AND deck_type = {(int)BattleDeckType.GAME_CHAPTER} AND chapter_id = {provider.Parameter}", userID, chapterID);
        }

        public static async Task<int> AddChapterBattleDeck(long userID, int chapterID, AbstractDataProvider provider)
        {
            var deck = await provider.Insert("battle_decks", new BattleDeckInfo()
            {
                UserID = userID,
                DeckType = BattleDeckType.GAME_CHAPTER,
                ChapterID = chapterID
            }, new[] { "deck_id" });

            return deck.DeckID;
        }

        public static async Task AddDefensePlacement(long userID, BattleDeckPlacementInfo placement, AbstractDataProvider provider)
        {
            var currentDeck = await GetDefenseBattleDeck(userID, provider);
            if (currentDeck != null)
            {
                placement.DeckID = currentDeck.DeckID;
                await provider.Insert("battle_deck_placements", placement);
            }
        }

        public static async Task AddDeckPlacement(long userID, BattleDeckPlacementInfo placement, AbstractDataProvider provider)
        {
            await provider.Insert("battle_deck_placements", placement);
        }

        public static async Task<List<BattleDeckPlacementInfo>> GetBattlePlacements(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<BattleDeckPlacementInfo>($"SELECT * FROM battle_deck_placements INNER JOIN battle_decks ON battle_decks.deck_id = battle_deck_placements.deck_id WHERE battle_decks.user_id = {provider.Parameter}", userID);
        }

        public static async Task<List<BattleDeckPlacementInfo>> GetBattlePlacements(long userID, int deckID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<BattleDeckPlacementInfo>($"SELECT * FROM battle_deck_placements INNER JOIN battle_decks ON battle_decks.deck_id = battle_deck_placements.deck_id WHERE battle_decks.user_id = {provider.Parameter} AND battle_decks.deck_id = {provider.Parameter}", userID, deckID);
        }

        public static async Task<PvPBattleRankUserInfo?> GetBattleRankUser(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = await provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id AND pvp_battle_rank.season_id = pvp_battle_progress.season_id
WHERE pvp_battle_progress.season_id = {provider.Parameter}
AND pvp_battle_progress.user_id = {provider.Parameter}", seasonID, userID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static async Task<PvPBattleRankProgressInfo?> GetBestRankInfo(long userID, AbstractDataProvider provider)
        {
            var info = await provider.ExecuteQuery<PvPBattleRankProgressInfo>($"SELECT * FROM pvp_battle_progress WHERE user_id = {provider.Parameter} ORDER BY score DESC", userID);
            if (info.Count == 0) return null;
            return info[0];
        }

        public static async Task<List<PvPBattleRankUserInfo>> GetBattleRankList(int seasonID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id AND pvp_battle_rank.season_id = pvp_battle_progress.season_id
WHERE pvp_battle_progress.season_id = {provider.Parameter}
ORDER BY pvp_battle_progress.score DESC
LIMIT 100", seasonID);
        }

        public static async Task<List<PvPBattleRankUserInfo>> GetNearbyBattleList(long userID, int seasonID, int score, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_progress.*
FROM pvp_battle_progress
INNER JOIN battle_decks
ON battle_decks.user_id = pvp_battle_progress.user_id
WHERE pvp_battle_progress.season_id = {provider.Parameter}
AND pvp_battle_progress.user_id != {provider.Parameter}
AND battle_decks.deck_type = {(int)BattleDeckType.PVP_DEFENSE}
ORDER BY ABS(pvp_battle_progress.score - {provider.Parameter}) ASC
LIMIT 100", seasonID, userID, score);
        }

        public static async Task<List<PvPBattleRankUserInfo>> GetGuildBattleRankList(int seasonID, AbstractDataProvider provider, int guildID)
        {
            return await provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id AND pvp_battle_rank.season_id = pvp_battle_progress.season_id
WHERE guilds.guild_uid = {provider.Parameter}
AND pvp_battle_progress.season_id = {provider.Parameter}
ORDER BY pvp_battle_progress.score DESC
LIMIT 100", guildID, seasonID);
        }

        public static async Task<List<PvPBattleRankUserInfo>> GetGradeBattleRankList(int seasonID, AbstractDataProvider provider, int minScore, int maxScore)
        {
            return await provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id AND pvp_battle_rank.season_id = pvp_battle_progress.season_id
WHERE pvp_battle_progress.score >= {provider.Parameter}
AND pvp_battle_progress.score <= {provider.Parameter}
AND pvp_battle_progress.season_id = {provider.Parameter}
ORDER BY pvp_battle_progress.score DESC
LIMIT 100", minScore, maxScore, seasonID);
        }

        public static async Task<List<PvPBattleRankUserInfo>> GetFriendBattleRankList(int seasonID, AbstractDataProvider provider, long userID)
        {
            return await provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT * FROM 
(SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
INNER JOIN friend_requests ON pvp_battle_progress.user_id = friend_requests.sender_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id AND pvp_battle_rank.season_id = pvp_battle_progress.season_id
WHERE friend_requests.receiver_id = {provider.Parameter}
AND friend_requests.is_accepted = true
AND pvp_battle_progress.season_id = {provider.Parameter}

UNION ALL

SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
INNER JOIN friend_requests ON pvp_battle_progress.user_id = friend_requests.receiver_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id AND pvp_battle_rank.season_id = pvp_battle_progress.season_id
WHERE friend_requests.sender_id = {provider.Parameter}
AND friend_requests.is_accepted = true
AND pvp_battle_progress.season_id = {provider.Parameter}) AS p
ORDER BY p.score DESC
LIMIT 100", userID, seasonID, userID, seasonID);
        }

        public static async Task<PvPBattleRankUserProgressInfo> GetBattleRankProgress(long userID, int seasonID, AbstractDataProvider provider)
        {
            return (await provider.ExecuteQuery<PvPBattleRankUserProgressInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*
FROM pvp_battle_progress
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id AND pvp_battle_rank.season_id = pvp_battle_progress.season_id
WHERE pvp_battle_rank.season_id = {provider.Parameter}
AND pvp_battle_progress.user_id = {provider.Parameter}
ORDER BY score DESC", seasonID, userID))[0];
        }

        public static async Task<List<PvPBattleUserLog>> GetUserDefenseLog(long userID, int seasonID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleUserLog>(@$"
SELECT pvp_battle_log.*, offense_user.nickname AS offense_nickname, defense_user.nickname AS defense_nickname
FROM pvp_battle_log
INNER JOIN game_users offense_user ON pvp_battle_log.offense_id = offense_user.user_id
INNER JOIN game_users defense_user ON pvp_battle_log.defense_id = defense_user.user_id
WHERE pvp_battle_log.defense_id = {provider.Parameter}
AND pvp_battle_log.season_id = {provider.Parameter}
AND pvp_battle_log.winner_id != 0
ORDER BY pvp_battle_log.log_id DESC
LIMIT 25", userID, seasonID);
        }

        public static async Task<List<PvPBattleUserLog>> GetUserOffenseLog(long userID, int seasonID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleUserLog>(@$"
SELECT pvp_battle_log.*, offense_user.nickname AS offense_nickname, defense_user.nickname AS defense_nickname
FROM pvp_battle_log
INNER JOIN game_users offense_user ON pvp_battle_log.offense_id = offense_user.user_id
INNER JOIN game_users defense_user ON pvp_battle_log.defense_id = defense_user.user_id
WHERE pvp_battle_log.offense_id = {provider.Parameter}
AND pvp_battle_log.season_id = {provider.Parameter}
AND pvp_battle_log.winner_id != 0
ORDER BY pvp_battle_log.log_id DESC
LIMIT 25", userID, seasonID);
        }

        public static async Task<List<PvPBattleLogCharacter>> GetBattleLogCharacterList(int logID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleLogCharacter>($"SELECT * FROM pvp_battle_character_log WHERE log_id = {provider.Parameter}", logID);
        }

        public static async Task<List<PvPBattleLogCharacter>> GetRecentBattleDefenseCharacterList(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleLogCharacter>(@$"
SELECT pvp_battle_character_log.* 
FROM pvp_battle_character_log 
INNER JOIN pvp_battle_log
ON pvp_battle_character_log.log_id = pvp_battle_log.log_id
WHERE pvp_battle_log.log_id IN (
    SELECT pvp_battle_log.log_id
    FROM pvp_battle_log
    WHERE pvp_battle_log.defense_id = {provider.Parameter}
    AND pvp_battle_log.winner_id != 0
    ORDER BY pvp_battle_log.log_id DESC
    LIMIT 100
)", userID, userID);
        }

        public static async Task<List<PvPBattleLogCharacter>> GetRecentBattleOffenseCharacterList(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleLogCharacter>(@$"
SELECT pvp_battle_character_log.* 
FROM pvp_battle_character_log 
INNER JOIN pvp_battle_log
ON pvp_battle_character_log.log_id = pvp_battle_log.log_id
WHERE pvp_battle_log.log_id IN (
    SELECT pvp_battle_log.log_id
    FROM pvp_battle_log
    WHERE pvp_battle_log.offense_id = {provider.Parameter}
    AND pvp_battle_log.winner_id != 0
    ORDER BY pvp_battle_log.log_id DESC
    LIMIT 100
)", userID, userID);
        }

        public static async Task<List<PvPBattleStatsInfo>> GetBattleStats(long userID, int seasonID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleStatsInfo>($"SELECT * FROM pvp_battle_stats WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
        }

        public static async Task<PvPBattleStatsInfo?> GetBattleStats(long userID, int seasonID, BattleStatsType type, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<PvPBattleStatsInfo>($"SELECT * FROM pvp_battle_stats WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND type = {provider.Parameter}", userID, seasonID, (int)type);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task<PvPBattleRankProgressInfo?> GetBattleRankProgressInfo(long userID, int seasonID, AbstractDataProvider provider)
        {
            var info = await provider.ExecuteQuery<PvPBattleRankProgressInfo>($"SELECT * FROM pvp_battle_progress WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            if (info.Count == 0) return null;
            return info[0];
        }

        public static async Task<List<PvPBattleRankProgressInfo>> GetAllBattleRankProgress(int seasonID, AbstractDataProvider provider)
        {
            var info = await provider.ExecuteQuery<PvPBattleRankProgressInfo>($"SELECT * FROM pvp_battle_progress WHERE season_id = {provider.Parameter}", seasonID);
            return info;
        }

        public static async Task EnsurePlayerBattleData(long userID, int seasonID, AbstractDataProvider provider)
        {
            if (await GetBattleRankProgressInfo(userID, seasonID, provider) == null)
            {
                await provider.Insert("pvp_battle_progress", new PvPBattleRankProgressInfo()
                {
                    UserID = userID,
                    SeasonID = seasonID,
                    Score = 900,
                    DailyWins = 0,
                    ConsecutiveWins = 0,
                    WinResetTime = 0,
                    ListResetTime = 0,
                    DailyResetTime = 0
                });
            }

            var progress = await GetBattleRankProgressInfo(userID, seasonID, provider);
            if (await GetBattleStats(userID, seasonID, BattleStatsType.ATTACK, provider) == null)
            {
                await provider.Insert("pvp_battle_stats", new PvPBattleStatsInfo()
                {
                    UserID = userID,
                    SeasonID = seasonID,
                    Type = BattleStatsType.ATTACK,
                    StartingScore = progress?.Score ?? 900,
                    WinCount = 0,
                    LoseCount = 0,
                    NexusWins = 0,
                    NexusLosses = 0,
                    EnemiesKilled = 0,
                    ArmiesKilled = 0,
                    HonorGained = 0,
                    ScoreGained = 0
                });
            }

            if (await GetBattleStats(userID, seasonID, BattleStatsType.DEFENSE, provider) == null)
            {
                await provider.Insert("pvp_battle_stats", new PvPBattleStatsInfo()
                {
                    UserID = userID,
                    SeasonID = seasonID,
                    Type = BattleStatsType.DEFENSE,
                    StartingScore = progress?.Score ?? 900,
                    WinCount = 0,
                    LoseCount = 0,
                    NexusWins = 0,
                    NexusLosses = 0,
                    EnemiesKilled = 0,
                    ArmiesKilled = 0,
                    HonorGained = 0,
                    ScoreGained = 0
                });
            }

            if (progress != null && progress.DailyResetTime <= CSPSUtil.GetShortTimestamp())
            {
                await provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET daily_wins = 0, daily_reset_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", CSPSUtil.ToShortTimestamp(CSPSUtil.GetTomorrowTimestamp()), userID, seasonID);
            }

            if (progress != null && progress.WinResetTime != 0 && progress.WinResetTime <= CSPSUtil.GetShortTimestamp())
            {
                await provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET consecutive_wins = 0, win_reset_time = 0 WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            }
        }

        public static async Task<long> GetNextOpponent(long userID, int seasonID, AbstractDataProvider provider)
        {
            var progress = await GetBattleRankProgress(userID, seasonID, provider);
            var targetOpponents = await GetNearbyBattleList(userID, seasonID, progress.Score, provider);
            if (targetOpponents.Count == 0) return 0;
            var selection = CSPSUtil.GetRandomItem(targetOpponents, x => 1);
            return selection.UserID;
        }

        public static async Task UpdatePlayerScore(long userID, int seasonID, int scoreChange, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET score = score + {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", scoreChange, userID, seasonID);
        }

        public static async Task PutUpdatedStats(long userID, int seasonID, PvPBattleStatsInfo stats, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($@"
UPDATE pvp_battle_stats
SET win_count = win_count + {provider.Parameter},
lose_count = lose_count + {provider.Parameter},
nexus_wins = nexus_wins + {provider.Parameter},
nexus_losses = nexus_losses + {provider.Parameter},
enemies_killed = enemies_killed + {provider.Parameter},
armies_killed = armies_killed + {provider.Parameter},
honor_gained = honor_gained + {provider.Parameter},
score_gained = score_gained + {provider.Parameter}
WHERE user_id = {provider.Parameter} 
AND type = {provider.Parameter}
AND season_id = {provider.Parameter}", 
                stats.WinCount, stats.LoseCount, stats.NexusWins, stats.NexusLosses, stats.EnemiesKilled, stats.ArmiesKilled, stats.HonorGained, stats.ScoreGained,
                userID, (int)stats.Type, seasonID
            );
        }

        public static async Task UpdateWinStreak(long userID, int seasonID, int wins, AbstractDataProvider provider)
        {
            var reset = CSPSUtil.GetShortTimestamp() + TimeSpan.SecondsPerHour;
            await provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET consecutive_wins = {provider.Parameter}, win_reset_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", wins, reset, userID, seasonID);
        }

        public static async Task AddDailyWin(long userID, int seasonID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET daily_wins = daily_wins + 1 WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
        }

        public static async Task CreateDefenseLog(int seasonID, long offenseID, long defenseID, int offenseScore, int defenseScore, List<int> offenseCharacters, List<int> defenseCharacters, AbstractDataProvider provider)
        {
            var log = await provider.Insert("pvp_battle_log", new PvPBattleLog()
            {
                SeasonID = seasonID,
                OffenseID = offenseID,
                DefenseID = defenseID,
                OffenseScore = offenseScore,
                DefenseScore = defenseScore,
                WinnerID = 0,
                RevengePoints = 0
            }, new[] { "log_id" });

            var index = 0;
            foreach (var character in offenseCharacters)
            {
                var characterDetail = await CharacterManager.GetCharacterByID(character, provider);
                if (characterDetail == null) continue;

                var costume = await EquipmentManager.GetCharacterCostume(character, provider);
                var costumeID = costume != null ? (await EquipmentManager.GetCostumeByID(costume.CostumeId, provider)).ID : 0;
                await provider.Insert("pvp_battle_character_log", new PvPBattleLogCharacter()
                {
                    LogID = log.LogID,
                    UserID = offenseID,
                    CharacterSlot = index++,
                    CharacterID = characterDetail.ID,
                    Level = characterDetail.Level,
                    Costume = costumeID
                });
            }

            index = 0;
            foreach (var character in defenseCharacters)
            {
                var characterDetail = await CharacterManager.GetCharacterByID(character, provider);
                if (characterDetail == null) continue;

                var costume = await EquipmentManager.GetCharacterCostume(character, provider);
                var costumeID = costume != null ? (await EquipmentManager.GetCostumeByID(costume.CostumeId, provider)).ID : 0;
                await provider.Insert("pvp_battle_character_log", new PvPBattleLogCharacter()
                {
                    LogID = log.LogID,
                    UserID = defenseID,
                    CharacterSlot = index++,
                    CharacterID = characterDetail.ID,
                    Level = characterDetail.Level,
                    Costume = costumeID
                });
            }
        }

        public static async Task UpdateBattleLogWinner(long offenseID, long defenseID, long winnerID, int seasonID, int honorPoint, AbstractDataProvider provider)
        {
            var latestBattleLog = await provider.ExecuteQuery<PvPBattleLog>($"SELECT * FROM pvp_battle_log WHERE season_id = {provider.Parameter} AND offense_id = {provider.Parameter} AND defense_id = {provider.Parameter} ORDER BY log_id DESC", seasonID, offenseID, defenseID);
            if (latestBattleLog.Count == 0) return;

            var logID = latestBattleLog[0].LogID;
            await provider.ExecuteQueryNoResult($"UPDATE pvp_battle_log SET winner_id = {provider.Parameter}, revenge_points = {provider.Parameter} WHERE log_id = {provider.Parameter}", winnerID, honorPoint, logID);
        }

        public static async Task<List<PvPBattleRewardInfo>> GetPendingBattleRewards(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<PvPBattleRewardInfo>($"SELECT * FROM pvp_battle_rewards WHERE user_id = {provider.Parameter} AND reward_state = false", userID);
        }

        public static async Task CompletePendingBattleRewards(long userID, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE pvp_battle_rewards SET reward_state = true WHERE user_id = {provider.Parameter}", userID);
        }
    }
}