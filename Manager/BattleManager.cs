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
        public static List<ObjectBuffInfo> GetObjectBuffsByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<ObjectBuffInfo>($"SELECT * FROM object_buffs WHERE user_id = {provider.Parameter}", userID);
        }

        public static void CreateObjectBuff(long userID, int buffID, AbstractDataProvider provider)
        {
            provider.Insert("object_buffs", new ObjectBuffInfo() { ID = buffID, Level = 1, UserID = userID });
        }

        public static void CreateNewSeason(AbstractDataProvider provider)
        {
            var current = GetActiveBattleSeasons(provider).FirstOrDefault(x => x.ID == 2);
            if (current == null)
            {
                provider.Insert("battle_seasons", new BattleSeasonInfo()
                {
                    Season = 1,
                    StartTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthStartTimestamp()),
                    EndTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthEndTimestamp())
                }, new string[] { "idx" });
            }
        }

        public static List<BattleSeasonInfo> GetActiveBattleSeasons(AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetShortTimestamp();
            return provider.ExecuteQuery<BattleSeasonInfo>($"SELECT * FROM battle_seasons WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", timestamp, timestamp);
        }

        public static List<BattleDeckInfo> GetBattleDecks(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<BattleDeckInfo>($"SELECT * FROM battle_decks WHERE user_id = {provider.Parameter}", userID);
        }

        public static BattleDeckInfo? GetDefenseBattleDeck(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<BattleDeckInfo>($"SELECT * FROM battle_decks WHERE user_id = {provider.Parameter} AND deck_type = {(int)BattleDeckType.PVP_DEFENSE}", userID).FirstOrDefault();
        }

        public static List<BattleDeckInfo> GetChapterBattleDeck(long userID, int chapterID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<BattleDeckInfo>($"SELECT * FROM battle_decks WHERE user_id = {provider.Parameter} AND deck_type = {(int)BattleDeckType.GAME_CHAPTER} AND chapter_id = {provider.Parameter}", userID, chapterID);
        }

        public static void ResetDefenseBattleDeck(long userID, AbstractDataProvider provider)
        {
            var currentDeck = GetDefenseBattleDeck(userID, provider);
            if (currentDeck != null)
            {
                provider.ExecuteQueryNoResult($"DELETE FROM battle_deck_placements WHERE deck_id = {provider.Parameter}", currentDeck.DeckID);
            }
            else
            {
                provider.Insert("battle_decks", new BattleDeckInfo()
                {
                    UserID = userID,
                    DeckType = BattleDeckType.PVP_DEFENSE
                }, new[] { "deck_id" });
            }
        }

        public static void ResetChapterBattleDeck(long userID, int chapterID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($@"
DELETE FROM battle_deck_placements 
WHERE deck_id IN (
    SELECT deck_id 
    FROM battle_decks 
    WHERE user_id = {provider.Parameter}
    AND deck_type = {(int)BattleDeckType.GAME_CHAPTER}
    AND chapter_id = {provider.Parameter}
)", userID, chapterID);

            provider.ExecuteQueryNoResult($"DELETE FROM battle_decks WHERE user_id = {provider.Parameter} AND deck_type = {(int)BattleDeckType.GAME_CHAPTER} AND chapter_id = {provider.Parameter}", userID, chapterID);
        }

        public static int AddChapterBattleDeck(long userID, int chapterID, AbstractDataProvider provider)
        {
            var deck = provider.Insert("battle_decks", new BattleDeckInfo()
            {
                UserID = userID,
                DeckType = BattleDeckType.GAME_CHAPTER,
                ChapterID = chapterID
            }, new[] { "deck_id" });

            return deck.DeckID;
        }

        public static void AddDefensePlacement(long userID, BattleDeckPlacementInfo placement, AbstractDataProvider provider)
        {
            var currentDeck = GetDefenseBattleDeck(userID, provider);
            if (currentDeck != null)
            {
                placement.DeckID = currentDeck.DeckID;
                provider.Insert("battle_deck_placements", placement);
            }
        }

        public static void AddDeckPlacement(long userID, BattleDeckPlacementInfo placement, AbstractDataProvider provider)
        {
            provider.Insert("battle_deck_placements", placement);
        }

        public static List<BattleDeckPlacementInfo> GetBattlePlacements(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<BattleDeckPlacementInfo>($"SELECT * FROM battle_deck_placements INNER JOIN battle_decks ON battle_decks.deck_id = battle_deck_placements.deck_id WHERE battle_decks.user_id = {provider.Parameter}", userID);
        }

        public static List<BattleDeckPlacementInfo> GetBattlePlacements(long userID, int deckID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<BattleDeckPlacementInfo>($"SELECT * FROM battle_deck_placements INNER JOIN battle_decks ON battle_decks.deck_id = battle_deck_placements.deck_id WHERE battle_decks.user_id = {provider.Parameter} AND battle_decks.deck_id = {provider.Parameter}", userID, deckID);
        }

        public static PvPBattleRankUserInfo? GetBattleRankUser(long userID, int seasonID, AbstractDataProvider provider)
        {
            var result = provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id
WHERE pvp_battle_rank.season_id = {provider.Parameter}
AND pvp_battle_progress.user_id = {provider.Parameter}", seasonID, userID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static PvPBattleRankProgressInfo? GetBestRankInfo(long userID, AbstractDataProvider provider)
        {
            var info = provider.ExecuteQuery<PvPBattleRankProgressInfo>($"SELECT * FROM pvp_battle_progress WHERE user_id = {provider.Parameter} ORDER BY score DESC", userID);
            if (info.Count == 0) return null;
            return info[0];
        }

        public static List<PvPBattleRankUserInfo> GetBattleRankList(int seasonID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id
WHERE pvp_battle_rank.season_id = {provider.Parameter}
ORDER BY pvp_battle_progress.score DESC
LIMIT 100", seasonID);
        }

        public static List<PvPBattleRankUserInfo> GetNearbyBattleList(long userID, int seasonID, int score, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT *
FROM pvp_battle_progress
WHERE pvp_battle_progress.season_id = {provider.Parameter}
AND pvp_battle_progress.user_id != {provider.Parameter}
ORDER BY ABS(pvp_battle_progress.score - {provider.Parameter}) ASC
LIMIT 100", seasonID, userID, score);
        }

        public static List<PvPBattleRankUserInfo> GetGuildBattleRankList(int seasonID, AbstractDataProvider provider, int guildID)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id
WHERE guilds.guild_uid = {provider.Parameter}
AND pvp_battle_rank.season_id = {provider.Parameter}
ORDER BY pvp_battle_progress.score DESC
LIMIT 100", guildID, seasonID);
        }

        public static List<PvPBattleRankUserInfo> GetGradeBattleRankList(int seasonID, AbstractDataProvider provider, int minScore, int maxScore)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id
WHERE pvp_battle_progress.score >= {provider.Parameter}
AND pvp_battle_progress.score <= {provider.Parameter}
AND pvp_battle_rank.season_id = {provider.Parameter}
ORDER BY pvp_battle_progress.score DESC
LIMIT 100", minScore, maxScore, seasonID);
        }

        public static List<PvPBattleRankUserInfo> GetFriendBattleRankList(int seasonID, AbstractDataProvider provider, long userID)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
INNER JOIN friend_requests ON pvp_battle_progress.user_id = friend_requests.sender_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id
WHERE friend_requests.receiver_id = {provider.Parameter}
AND friend_requests.is_accepted = true
AND pvp_battle_rank.season_id = {provider.Parameter}

UNION ALL

SELECT pvp_battle_rank.rank, pvp_battle_progress.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_progress
INNER JOIN game_users ON pvp_battle_progress.user_id = game_users.user_id
INNER JOIN friend_requests ON pvp_battle_progress.user_id = friend_requests.receiver_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id
WHERE friend_requests.sender_id = {provider.Parameter}
AND friend_requests.is_accepted = true
AND pvp_battle_rank.season_id = {provider.Parameter}
ORDER BY pvp_battle_progress.score DESC
LIMIT 100", userID, seasonID, userID, seasonID);
        }

        public static PvPBattleRankUserProgressInfo GetBattleRankProgress(long userID, int seasonID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleRankUserProgressInfo>(@$"
SELECT pvp_battle_rank.rank, pvp_battle_progress.*
FROM pvp_battle_progress
LEFT JOIN pvp_battle_rank ON pvp_battle_rank.user_id = pvp_battle_progress.user_id
WHERE pvp_battle_rank.season_id = {provider.Parameter}
AND pvp_battle_progress.user_id = {provider.Parameter}
ORDER BY score DESC", seasonID, userID)[0];
        }

        public static List<PvPBattleUserLog> GetUserDefenseLog(long userID, int seasonID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleUserLog>(@$"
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

        public static List<PvPBattleUserLog> GetUserOffenseLog(long userID, int seasonID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleUserLog>(@$"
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

        public static List<PvPBattleLogCharacter> GetBattleLogCharacterList(int logID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleLogCharacter>($"SELECT * FROM pvp_battle_character_log WHERE log_id = {provider.Parameter}", logID);
        }

        public static List<PvPBattleLogCharacter> GetRecentBattleDefenseCharacterList(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleLogCharacter>(@$"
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

        public static List<PvPBattleLogCharacter> GetRecentBattleOffenseCharacterList(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleLogCharacter>(@$"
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

        public static List<PvPBattleStatsInfo> GetBattleStats(long userID, int seasonID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleStatsInfo>($"SELECT * FROM pvp_battle_stats WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
        }

        public static PvPBattleStatsInfo? GetBattleStats(long userID, int seasonID, BattleStatsType type, AbstractDataProvider provider)
        {
            var results = provider.ExecuteQuery<PvPBattleStatsInfo>($"SELECT * FROM pvp_battle_stats WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND type = {provider.Parameter}", userID, seasonID, (int)type);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static PvPBattleRankProgressInfo? GetBattleRankProgressInfo(long userID, int seasonID, AbstractDataProvider provider)
        {
            var info = provider.ExecuteQuery<PvPBattleRankProgressInfo>($"SELECT * FROM pvp_battle_progress WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            if (info.Count == 0) return null;
            return info[0];
        }

        public static void EnsurePlayerBattleData(long userID, int seasonID, AbstractDataProvider provider)
        {
            if (GetBattleRankProgressInfo(userID, seasonID, provider) == null)
            {
                provider.Insert("pvp_battle_progress", new PvPBattleRankProgressInfo()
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

            var progress = GetBattleRankProgressInfo(userID, seasonID, provider);
            if (GetBattleStats(userID, seasonID, BattleStatsType.ATTACK, provider) == null)
            {
                provider.Insert("pvp_battle_stats", new PvPBattleStatsInfo()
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

            if (GetBattleStats(userID, seasonID, BattleStatsType.DEFENSE, provider) == null)
            {
                provider.Insert("pvp_battle_stats", new PvPBattleStatsInfo()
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
                provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET daily_wins = 0, daily_reset_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", CSPSUtil.ToShortTimestamp(CSPSUtil.GetTomorrowTimestamp()), userID, seasonID);
            }

            if (progress != null && progress.WinResetTime != 0 && progress.WinResetTime <= CSPSUtil.GetShortTimestamp())
            {
                provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET consecutive_wins = 0, win_reset_time = 0 WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            }
        }

        public static long GetNextOpponent(long userID, int seasonID, AbstractDataProvider provider)
        {
            var progress = GetBattleRankProgress(userID, seasonID, provider);
            var targetOpponents = GetNearbyBattleList(userID, seasonID, progress.Score, provider);
            var selection = CSPSUtil.GetRandomItem(targetOpponents, x => 1);
            return selection.UserID;
        }

        public static void UpdatePlayerScore(long userID, int seasonID, int scoreChange, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET score = score + {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", scoreChange, userID, seasonID);
        }

        public static void PutUpdatedStats(long userID, int seasonID, PvPBattleStatsInfo stats, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($@"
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

        public static void UpdateWinStreak(long userID, int seasonID, int wins, AbstractDataProvider provider)
        {
            var reset = CSPSUtil.GetShortTimestamp() + TimeSpan.SecondsPerHour;
            provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET consecutive_wins = {provider.Parameter}, win_reset_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", wins, reset, userID, seasonID);
        }

        public static void AddDailyWin(long userID, int seasonID, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET daily_wins = daily_wins + 1 WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
        }

        public static void CreateDefenseLog(int seasonID, long offenseID, long defenseID, int offenseScore, int defenseScore, List<int> offenseCharacters, List<int> defenseCharacters, AbstractDataProvider provider)
        {
            var log = provider.Insert("pvp_battle_log", new PvPBattleLog()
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
                var characterDetail = CharacterManager.GetCharacterByID(character, provider);
                if (characterDetail == null) continue;

                var costume = EquipmentManager.GetCharacterCostume(character, provider);
                var costumeID = costume != null ? EquipmentManager.GetCostumeByID(costume.CostumeId, provider).ID : 0;
                provider.Insert("pvp_battle_character_log", new PvPBattleLogCharacter()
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
                var characterDetail = CharacterManager.GetCharacterByID(character, provider);
                if (characterDetail == null) continue;

                var costume = EquipmentManager.GetCharacterCostume(character, provider);
                var costumeID = costume != null ? EquipmentManager.GetCostumeByID(costume.CostumeId, provider).ID : 0;
                provider.Insert("pvp_battle_character_log", new PvPBattleLogCharacter()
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

        public static void UpdateBattleLogWinner(long offenseID, long defenseID, long winnerID, int seasonID, int honorPoint, AbstractDataProvider provider)
        {
            var latestBattleLog = provider.ExecuteQuery<PvPBattleLog>($"SELECT * FROM pvp_battle_log WHERE season_id = {provider.Parameter} AND offense_id = {provider.Parameter} AND defense_id = {provider.Parameter} ORDER BY log_id DESC", seasonID, offenseID, defenseID);
            if (latestBattleLog.Count == 0) return;

            var logID = latestBattleLog[0].LogID;
            provider.ExecuteQueryNoResult($"UPDATE pvp_battle_log SET winner_id = {provider.Parameter}, revenge_points = {provider.Parameter} WHERE log_id = {provider.Parameter}", winnerID, honorPoint, logID);
        }
    }
}