using CSPS.Data.DBO;
using CSPS.Data.Game;
using GenHTTP.Api.Protocol;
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

        public static void AddDefensePlacement(long userID, BattleDeckPlacementInfo placement, AbstractDataProvider provider)
        {
            var currentDeck = GetDefenseBattleDeck(userID, provider);
            if (currentDeck != null)
            {
                placement.DeckID = currentDeck.DeckID;
                provider.Insert("battle_deck_placements", placement);
            }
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
SELECT * FROM (
SELECT ROW_NUMBER() OVER(ORDER BY pvp_battle_rank.score DESC) AS rank, pvp_battle_rank.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_rank
INNER JOIN game_users ON pvp_battle_rank.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
WHERE pvp_battle_rank.season_id = {provider.Parameter}
)
WHERE user_id = {provider.Parameter}", seasonID, userID);
            if (result.Count == 0) return null;
            return result[0];
        }

        public static PvPBattleRankInfo? GetBestRankInfo(long userID, AbstractDataProvider provider)
        {
            var info = provider.ExecuteQuery<PvPBattleRankInfo>($"SELECT * FROM pvp_battle_rank WHERE user_id = {provider.Parameter} ORDER BY score DESC", userID);
            if (info.Count == 0) return null;
            return info[0];
        }

        public static List<PvPBattleRankUserInfo> GetBattleRankList(int seasonID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT * FROM
(SELECT ROW_NUMBER() OVER(ORDER BY pvp_battle_rank.score DESC) AS rank, pvp_battle_rank.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_rank
INNER JOIN game_users ON pvp_battle_rank.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
WHERE pvp_battle_rank.season_id = {provider.Parameter}
ORDER BY pvp_battle_rank.score DESC)
LIMIT 100", seasonID);
        }

        public static List<PvPBattleRankUserInfo> GetNearbyBattleList(int seasonID, int score, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT *
FROM pvp_battle_rank
WHERE pvp_battle_rank.season_id = {provider.Parameter}
ORDER BY ABS(pvp_battle_rank.score - {provider.Parameter}) ASC
LIMIT 10", seasonID, score);
        }

        public static List<PvPBattleRankUserInfo> GetGuildBattleRankList(int seasonID, AbstractDataProvider provider, int guildID)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT ROW_NUMBER() OVER(ORDER BY pvp_battle_rank.score DESC) AS rank, pvp_battle_rank.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_rank
INNER JOIN game_users ON pvp_battle_rank.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
WHERE guilds.guild_uid = {provider.Parameter}
AND pvp_battle_rank.season_id = {provider.Parameter}
ORDER BY pvp_battle_rank.score DESC
LIMIT 100", guildID, seasonID);
        }

        public static List<PvPBattleRankUserInfo> GetGradeBattleRankList(int seasonID, AbstractDataProvider provider, int minScore, int maxScore)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT ROW_NUMBER() OVER(ORDER BY pvp_battle_rank.score DESC) AS rank, pvp_battle_rank.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_rank
INNER JOIN game_users ON pvp_battle_rank.user_id = game_users.user_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
WHERE pvp_battle_rank.score >= {provider.Parameter}
AND pvp_battle_rank.score <= {provider.Parameter}
AND pvp_battle_rank.season_id = {provider.Parameter}
ORDER BY pvp_battle_rank.score DESC
LIMIT 100", minScore, maxScore, seasonID);
        }

        public static List<PvPBattleRankUserInfo> GetFriendBattleRankList(int seasonID, AbstractDataProvider provider, long userID)
        {
            return provider.ExecuteQuery<PvPBattleRankUserInfo>(@$"
SELECT ROW_NUMBER() OVER(ORDER BY score DESC) AS rank, * FROM (
SELECT pvp_battle_rank.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_rank
INNER JOIN game_users ON pvp_battle_rank.user_id = game_users.user_id
INNER JOIN friend_requests ON pvp_battle_rank.user_id = friend_requests.sender_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
WHERE friend_requests.receiver_id = {provider.Parameter}
AND friend_requests.is_accepted = true
AND pvp_battle_rank.season_id = {provider.Parameter}

UNION ALL

SELECT pvp_battle_rank.*, game_users.nickname, game_users.level, guilds.guild_name
FROM pvp_battle_rank
INNER JOIN game_users ON pvp_battle_rank.user_id = game_users.user_id
INNER JOIN friend_requests ON pvp_battle_rank.user_id = friend_requests.receiver_id
LEFT JOIN guild_users ON game_users.user_id = guild_users.user_id
LEFT JOIN guilds ON guild_users.guild_uid = guilds.guild_uid
WHERE friend_requests.sender_id = {provider.Parameter}
AND friend_requests.is_accepted = true
AND pvp_battle_rank.season_id = {provider.Parameter}
)
ORDER BY score DESC
LIMIT 100", userID, seasonID, userID, seasonID);
        }

        public static PvPBattleRankUserProgressInfo GetBattleRankProgress(long userID, int seasonID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleRankUserProgressInfo>(@$"
SELECT * FROM (
SELECT ROW_NUMBER() OVER(ORDER BY pvp_battle_rank.score DESC) AS rank, pvp_battle_rank.score, pvp_battle_progress.*
FROM pvp_battle_rank
INNER JOIN pvp_battle_progress ON pvp_battle_rank.user_id = pvp_battle_progress.user_id
WHERE pvp_battle_rank.season_id = {provider.Parameter}
)
WHERE user_id = {provider.Parameter}
ORDER BY score DESC", seasonID, userID)[0];
        }

        public static List<PvPBattleUserLog> GetUserDefenseLog(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleUserLog>(@$"
SELECT pvp_battle_log.*, offense_user.nickname, defense_user.nickname
FROM pvp_battle_log
INNER JOIN game_users offense_user ON pvp_battle_log.offense_id = offense_user.user_id
INNER JOIN game_users defense_user ON pvp_battle_log.defense_id = defense_user.user_id
WHERE pvp_battle_log.defense_id = {provider.Parameter}
ORDER BY pvp_battle_log.log_id DESC
LIMIT 10", userID);
        }

        public static List<PvPBattleLogCharacter> GetBattleLogCharacterList(int logID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleLogCharacter>($"SELECT * FROM pvp_battle_character_log WHERE log_id = {provider.Parameter}", logID);
        }

        public static List<PvPBattleLogCharacter> GetRecentBattleLogCharacterList(long userID, AbstractDataProvider provider)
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
    ORDER BY pvp_battle_log.log_id DESC
    LIMIT 10
)", userID, userID);
        }

        public static List<PvPBattleStatsInfo> GetBattleStats(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<PvPBattleStatsInfo>($"SELECT * FROM pvp_battle_stats WHERE user_id = {provider.Parameter}", userID);
        }

        public static PvPBattleRankProgressInfo? GetBattleRankProgressInfo(long userID, int seasonID, AbstractDataProvider provider)
        {
            var info = provider.ExecuteQuery<PvPBattleRankProgressInfo>($"SELECT * FROM pvp_battle_progress WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
            if (info.Count == 0) return null;
            return info[0];
        }

        public static void EnsurePlayerBattleData(long userID, int seasonID, AbstractDataProvider provider)
        {
            if (GetBattleRankUser(userID, seasonID, provider) == null)
            {
                provider.Insert("pvp_battle_rank", new PvPBattleRankInfo()
                {
                    UserID = userID,
                    SeasonID = seasonID,
                    Score = 900
                });
            }

            if (GetBattleRankProgressInfo(userID, seasonID, provider) == null)
            {
                provider.Insert("pvp_battle_progress", new PvPBattleRankProgressInfo()
                {
                    UserID = userID,
                    SeasonID = seasonID,
                    ConsecutiveWins = 0,
                    WinResetTime = 0,
                    ListResetTime = 0
                });
            }
        }

        public static List<PvPBattleOpponent> GetBattleList(long userID, int seasonID, AbstractDataProvider provider)
        {
            var progress = GetBattleRankProgress(userID, seasonID, provider);
            if (progress.ListResetTime < CSPSUtil.GetTimestamp())
            {
                provider.ExecuteQueryNoResult($"DELETE FROM pvp_battle_opponents WHERE user_id = {provider.Parameter}");
                UpdateBattleList(userID, seasonID, progress.Score, provider);
            }

            return provider.ExecuteQuery<PvPBattleOpponent>($"SELECT * FROM pvp_battle_opponents WHERE user_id = {provider.Parameter}", userID);
        }

        private static void UpdateBattleList(long userID, int seasonID, int score, AbstractDataProvider provider)
        {
            var targetOpponents = GetNearbyBattleList(seasonID, score, provider);
            var index = 0;
            foreach(var opponent in targetOpponents)
            {
                var deck = GetDefenseBattleDeck(opponent.UserID, provider);
                if (deck != null)
                {
                    provider.Insert("pvp_battle_opponents", new PvPBattleOpponent()
                    {
                        UserID = userID,
                        SlotNumber = index++,
                        State = EPvPBattleResultType.NONE,
                        OpponentID = opponent.UserID
                    });
                }
            }
            provider.ExecuteQueryNoResult($"UPDATE pvp_battle_progress SET list_reset_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", CSPSUtil.GetNextShopTimestamp(), userID, seasonID);
        }
    }
}