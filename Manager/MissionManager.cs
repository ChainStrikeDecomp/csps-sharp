using CSPS.Data.DBO;

namespace CSPS.Manager
{
    public class MissionManager
    {
        public static int CreateGuardianMission(long playerID, int rewardID, int setID, long startTime, long endTime, AbstractDataProvider provider)
        {
            var mission = new GuardianMissionInfo
            {
                UserId = playerID,
                RewardId = rewardID,
                SetId = setID,
                StartTime = startTime,
                EndTime = endTime,
                RewardReceived = false,
                CurrentPoints = 0
            };

            var result = provider.Insert("guardian_missions", mission, new[] { "id" });
            return result.Id;
        }

        public static GuardianMissionInfo GetActiveGuardianMission(long playerID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            var missions = provider.ExecuteQuery<GuardianMissionInfo>($"SELECT * FROM guardian_missions WHERE user_id = {provider.Parameter} AND start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", playerID, timestamp, timestamp);
            if (missions.Count == 0)
            {
                throw new Exception($"No active guardian mission exists for user {playerID}.");
            }

            // note: if there are multiple guardian missions active this will work oddly, this is more of a server ownership/bookkeeping thing though.
            return missions[0];
        }

        public static List<GuardianMissionCompletionInfo> GetInProgressGuardianMissions(int missionID, AbstractDataProvider provider)
        {
            var missions = provider.ExecuteQuery<GuardianMissionCompletionInfo>($"SELECT * FROM guardian_mission_completion WHERE id = {provider.Parameter}", missionID);
            return missions;
        }

        public static List<SpecialMissionCompletionInfo> GetInProgressSpecialMissions(long userID, AbstractDataProvider provider)
        {
            var missions = provider.ExecuteQuery<SpecialMissionCompletionInfo>($"SELECT * FROM special_mission_completion WHERE user_id = {provider.Parameter}", userID);
            return missions;
        }

        public static List<DailyQuestCompletionInfo> GetDailyQuestProgress(long userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            var missions = provider.ExecuteQuery<DailyQuestCompletionInfo>($"SELECT * FROM daily_quest_completion WHERE user_id = {provider.Parameter} AND insert_time >= {provider.Parameter}", userID, timestamp);
            return missions;
        }
    }
}