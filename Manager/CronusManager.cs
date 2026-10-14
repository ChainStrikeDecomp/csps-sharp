using CSPS.Data.DBO;
using CSPS.Data.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Manager;

public class CronusManager
{
    public static void CreateNewSeason(AbstractDataProvider provider)
    {
        var current = GetCurrentSeason(provider);
        if (current == null)
        {
            provider.Insert("cronus_seasons", new CronusSeasonInfo()
            {
                Season = CSPSUtil.GetRandomItem(CSVManager.CronusStages, x => 1).season,
                StartTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthStartTimestamp()),
                EndTime = CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthEndTimestamp())
            }, new string[] { "id" });

            provider.ExecuteQueryNoResult("UPDATE characters SET died_in_cronus = false, died_in_cronus_hard = false");
        }
    }

    public static CronusSeasonInfo? GetCurrentSeason(AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<CronusSeasonInfo>($"SELECT * FROM cronus_seasons WHERE start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}",
            CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthStartTimestamp()), CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthEndTimestamp()));
        if (result.Count == 0)
        {
            return null;
        }
        return result[0]; // if there are multiple ongoing seasons, this can be an issue. ideally server operator should not allow this.
    }

    public static CronusProgressInfo? GetProgress(long userID, int seasonID, int grade, AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<CronusProgressInfo>($"SELECT * FROM cronus_progress WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter}", userID, seasonID, grade);
        if (result.Count == 0)
        {
            return null;
        }
        return result[0];
    }

    public static void CreateProgress(long userID, int seasonID, int grade, AbstractDataProvider provider)
    {
        provider.Insert("cronus_progress", new CronusProgressInfo()
        {
            UserID = userID,
            SeasonID = seasonID,
            Grade = grade,
            BestFloor = 0,
            NextReviveTime = 0
        });
    }

    public static CronusProgressInfo? GetBestProgress(long userID, int grade, AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<CronusProgressInfo>($"SELECT * FROM cronus_progress WHERE user_id = {provider.Parameter} AND grade = {provider.Parameter} ORDER BY best_floor DESC", userID, grade);
        if (result.Count == 0)
        {
            return null;
        }
        return result[0];
    }

    public static List<CronusHiddenStageInfo> GetHiddenStageProgress(long userID, int seasonID, int grade, AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<CronusHiddenStageInfo>($"SELECT * FROM cronus_hidden_stages WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter}", userID, seasonID, grade);
        return result;
    }

    public static CronusHiddenStageInfo? GetHiddenStageProgress(long userID, int seasonID, int stageID, int grade, AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<CronusHiddenStageInfo>($"SELECT * FROM cronus_hidden_stages WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter} AND stage_id = {provider.Parameter}", userID, seasonID, grade, stageID);
        if (result.Count == 0) return null;
        return result[0];
    }

    public static List<CronusHiddenStageInfo> GetHiddenStageProgress(long userID, int seasonID, AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<CronusHiddenStageInfo>($"SELECT * FROM cronus_hidden_stages WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter}", userID, seasonID);
        return result;
    }

    public static List<CronusHiddenStageUnlockInfo> GetHiddenStageUnlocks(long userID, int seasonID, int grade, AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<CronusHiddenStageUnlockInfo>($"SELECT * FROM cronus_hidden_tracking WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter}", userID, seasonID, grade);
        return result;
    }

    public static List<DungeonRankingAggregate> GetStageRank(int stageID, AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<DungeonRankingAggregate>($@"
SELECT character_id, COUNT(*) AS count 
FROM cronus_tracking 
WHERE stage_id = {provider.Parameter}
GROUP BY character_id", stageID);
        return result;
    }

    public static List<CronusCreditInfo> GetStageCredit(int seasonID, int stageID, AbstractDataProvider provider)
    {
        var result = provider.ExecuteQuery<CronusCreditInfo>($@"
SELECT cronus_credit.*, game_users.nickname AS first_user_name
FROM cronus_credit 
INNER JOIN game_users
ON cronus_credit.first_user = game_users.user_id
WHERE season_id = {provider.Parameter}
AND stage_id = {provider.Parameter}", seasonID, stageID);
        return result;
    }

    public static void AddCronusCharacterTracking(long userID, int seasonID, int stageID, int characterID, AbstractDataProvider provider)
    {
        provider.Insert("cronus_tracking", new DungeonRankingInfo()
        {
            UserID = userID,
            SeasonID = seasonID,
            StageID = stageID,
            CharacterID = characterID
        }, new string[] { "id" });
    }

    public static void UpdateProgress(long userID, int seasonID, int grade, int floor, AbstractDataProvider provider)
    {
        provider.ExecuteQueryNoResult($"UPDATE cronus_progress SET best_floor = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter}", floor, userID, seasonID, grade);
    }

    public static void SetHiddenStageUnlock(long userID, int seasonID, int grade, int stageID, int unlockID, AbstractDataProvider provider)
    {
        provider.Insert("cronus_hidden_tracking", new CronusHiddenStageUnlockInfo()
        {
            UserID = userID,
            SeasonID = seasonID,
            Grade = grade,
            StageID = stageID,
            UnlockID = unlockID
        });
    }

    public static void UnlockHiddenStage(long userID, int seasonID, int grade, int stageID, AbstractDataProvider provider)
    {
        provider.Insert("cronus_hidden_stages", new CronusHiddenStageInfo()
        {
            UserID = userID,
            SeasonID = seasonID,
            Grade = grade,
            StageID = stageID,
            State = 1,
            MaxWave = 0,
            Entries = 3,
            BestTime = 0,
            StartTime = CSPSUtil.GetShortTimestamp(),
            EndTime = (int)CSPSUtil.ToShortTimestamp(CSPSUtil.GetMonthEndTimestamp())
        });

        if (GetStageCredit(seasonID, stageID, provider).Count == 0)
        {
            provider.Insert("cronus_credit", new CronusCreditInfo()
            {
                SeasonID = seasonID,
                StageID = stageID,
                FirstUser = userID
            }, new[] { "first_user_name" });
        }
    }

    public static void ClaimHiddenStageEntry(long userID, int seasonID, int grade, int stageID, AbstractDataProvider provider)
    {
        provider.ExecuteQueryNoResult($"UPDATE cronus_hidden_stages SET entries = entries - 1 WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter} AND stage_id = {provider.Parameter}", userID, seasonID, grade, stageID);
    }

    public static void UpdateHiddenStageWaveCount(long userID, int seasonID, int grade, int stageID, int waves, AbstractDataProvider provider)
    {
        provider.ExecuteQueryNoResult($"UPDATE cronus_hidden_stages SET max_wave = {provider.Parameter} WHERE user_id = {provider.Parameter} AND season_id = {provider.Parameter} AND grade = {provider.Parameter} AND stage_id = {provider.Parameter}", waves, userID, seasonID, grade, stageID);
    }
}
