using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Shared;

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
                CurrentDay = 1,
                StartTime = startTime,
                UpdateTime = CSPSUtil.GetMidnightTimestamp(),
                EndTime = endTime,
                RewardReceived = false,
                CurrentPoints = 0
            };

            var result = provider.Insert("guardian_missions", mission, new[] { "id" });
            return result.Id;
        }

        public static GuardianMissionInfo? GetActiveGuardianMission(long playerID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            var missions = provider.ExecuteQuery<GuardianMissionInfo>($"SELECT * FROM guardian_missions WHERE user_id = {provider.Parameter} AND start_time <= {provider.Parameter} AND end_time >= {provider.Parameter}", playerID, timestamp, timestamp);
            if (missions.Count == 0)
            {
                return null;
            }

            // note: if there are multiple guardian missions active this will work oddly, this is more of a server ownership/bookkeeping thing though.
            return missions[0];
        }

        public static void SetGuardianMissionDay(int missionID, int day, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            provider.ExecuteQueryNoResult($"UPDATE guardian_missions SET current_day = {provider.Parameter}, update_time = {provider.Parameter} WHERE id = {provider.Parameter}", day, timestamp, missionID);
        }

        public static void EndDateGuardianMission(int missionID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetMidnightTimestamp();
            provider.ExecuteQueryNoResult($"UPDATE guardian_missions SET current_day = 7, end_time = {provider.Parameter} WHERE id = {provider.Parameter}", timestamp, missionID);
        }

        public static void CompleteGuardianMission(int id, int missionID, int setID, int day, int points, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($@"
UPDATE guardian_mission_completion 
SET reward_received = true
WHERE id = {provider.Parameter}
AND mission_id = {provider.Parameter}
AND set_id = {provider.Parameter}
AND open_day = {provider.Parameter}", id, missionID, setID, day);

            provider.ExecuteQueryNoResult($@"
UPDATE guardian_missions 
SET current_points = current_points + {provider.Parameter}
WHERE id = {provider.Parameter}", points, id);
        }

        public static void ClaimGuardianMissionTotalReward(int id, int points, AbstractDataProvider provider)
        {
            provider.ExecuteQueryNoResult($@"
UPDATE guardian_missions 
SET current_points = current_points - {provider.Parameter}
WHERE id = {provider.Parameter}", points, id);
        }

        public static List<GuardianMissionCompletionInfo> GetInProgressGuardianMissions(int missionID, AbstractDataProvider provider)
        {
            var missions = provider.ExecuteQuery<GuardianMissionCompletionInfo>($"SELECT * FROM guardian_mission_completion WHERE id = {provider.Parameter}", missionID);
            return missions;
        }

        public static GuardianMissionCompletionInfo? GetGuardianMissionProgress(int id, int missionID, int setID, int day, AbstractDataProvider provider)
        {
            var missions = provider.ExecuteQuery<GuardianMissionCompletionInfo>($@"
SELECT * 
FROM guardian_mission_completion 
WHERE id = {provider.Parameter}
AND mission_id = {provider.Parameter}
AND set_id = {provider.Parameter}
AND open_day = {provider.Parameter}", id, missionID, setID, day);
            return missions.FirstOrDefault();
        }

        public static List<SpecialMissionCompletionInfo> GetCompletedSpecialMissions(long userID, AbstractDataProvider provider)
        {
            var missions = provider.ExecuteQuery<SpecialMissionCompletionInfo>($"SELECT * FROM special_mission_completion WHERE user_id = {provider.Parameter}", userID);
            return missions;
        }

        public static List<SpecialMissionProgressInfo> GetInProgressSpecialMissions(long userID, AbstractDataProvider provider)
        {
            var missions = provider.ExecuteQuery<SpecialMissionProgressInfo>($"SELECT * FROM special_mission_progress WHERE user_id = {provider.Parameter}", userID);
            return missions;
        }

        public static List<SpecialMissionProgressInfo> GetRewardReadySpecialMissions(long userID, AbstractDataProvider provider)
        {
            var result = new List<SpecialMissionProgressInfo>();

            var specialMissionCompletions = MissionManager.GetCompletedSpecialMissions(userID, provider);
            var specialMissionProgress = MissionManager.GetInProgressSpecialMissions(userID, provider);

            foreach (var mission in specialMissionProgress)
            {
                var completedMissionData = CSVManager.SpecialMissions.FindAll(x => x.id == mission.MissionId && x.clearValue < mission.Progress);
                foreach (var completion in completedMissionData)
                {
                    if (!specialMissionCompletions.Any(x => x.MissionId == mission.MissionId && x.ClearValue == completion.clearValue))
                    {
                        result.Add(new()
                        {
                            MissionId = mission.MissionId,
                            Progress = completion.clearValue
                        });
                    }
                }
            }

            return result;
        }

        public static void CompleteSpecialMission(long playerID, int missionID, int clearValue, AbstractDataProvider provider)
        {
            var mission = new SpecialMissionCompletionInfo
            {
                UserId = playerID,
                MissionId = missionID,
                ClearValue = clearValue
            };

            provider.Insert("special_mission_completion", mission);
        }

        public static List<GuardianMissionData> GetMissions(int missionID = 0, int conditionMode = 0, int conditionType = 0, bool includeEmptyType = false)
        {
            var allMissions = CSVManager.GuardianMissions.AsEnumerable();

            // filter
            if (missionID != 0) allMissions = allMissions.Where(x => x.id == missionID);
            if (conditionMode != 0) allMissions = allMissions.Where(x => x.conditionMode == conditionMode);
            if (conditionType != 0) allMissions = allMissions.Where(x => x.conditionType == conditionType || (x.conditionType == 0 && includeEmptyType));

            return allMissions.ToList();
        }

        public static void SetGuardianMissionProgressWithType(long userID, int progress, AbstractDataProvider provider, int missionID = 0, int conditionMode = 0, int conditionType = 0, bool includeEmptyType = false)
        {
            if (missionID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested mission update would target all mission!!");
            }

            SetGuardianMissionProgress(userID, GetMissions(missionID, conditionMode, conditionType, includeEmptyType: includeEmptyType), progress, provider);
        }

        public static void SetGuardianMissionProgress(long userID, List<GuardianMissionData> missions, int progress, AbstractDataProvider provider)
        {
            foreach (var mission in missions)
            {
                SetGuardianMissionProgress(userID, mission, progress, provider);
            }
        }

        public static void SetGuardianMissionProgress(long userID, GuardianMissionData mission, int progress, AbstractDataProvider provider)
        {
            var activeMission = GetActiveGuardianMission(userID, provider);
            if (activeMission != null)
            {
                if (GetGuardianMissionProgress(activeMission.Id, mission.id, mission.setID, mission.openDay, provider) == null)
                {
                    provider.Insert("guardian_mission_completion", new GuardianMissionCompletionInfo()
                    {
                        Id = activeMission.Id,
                        MissionId = mission.id,
                        SetId = mission.setID,
                        OpenDay = mission.openDay,
                        Progress = progress,
                        RewardReceived = false,
                        UpdateTime = CSPSUtil.GetTimestamp()
                    });
                }
                else
                {
                    provider.ExecuteQueryNoResult($"UPDATE guardian_mission_completion SET progress = {provider.Parameter} WHERE mission_id = {provider.Parameter} AND set_id = {provider.Parameter} AND open_day = {provider.Parameter} AND id = {provider.Parameter}", progress, mission.id, mission.setID, mission.openDay, activeMission.Id);
                }
            }
        }

        public static void AddGuardianMissionProgressWithType(long userID, int progress, AbstractDataProvider provider, int missionID = 0, int conditionMode = 0, int conditionType = 0, bool includeEmptyType = false)
        {
            if (missionID == 0 && conditionMode == 0 && conditionType == 0)
            {
                throw new Exception("Requested mission update would target all mission!!");
            }

            AddGuardianMissionProgress(userID, GetMissions(missionID, conditionMode, conditionType, includeEmptyType: includeEmptyType), progress, provider);
        }

        public static void AddGuardianMissionProgress(long userID, List<GuardianMissionData> missions, int progress, AbstractDataProvider provider)
        {
            foreach (var mission in missions)
            {
                AddGuardianMissionProgress(userID, mission, progress, provider);
            }
        }

        public static void AddGuardianMissionProgress(long userID, GuardianMissionData mission, int progress, AbstractDataProvider provider)
        {
            var activeMission = GetActiveGuardianMission(userID, provider);
            if (activeMission == null || mission.setID != activeMission.SetId || mission.openDay > activeMission.CurrentDay)
            {
                return;
            }

            if (GetGuardianMissionProgress(activeMission.Id, mission.id, mission.setID, mission.openDay, provider) == null)
            {
                provider.Insert("guardian_mission_completion", new GuardianMissionCompletionInfo()
                {
                    Id = activeMission.Id,
                    MissionId = mission.id,
                    SetId = mission.setID,
                    OpenDay = mission.openDay,
                    Progress = progress,
                    RewardReceived = false,
                    UpdateTime = CSPSUtil.GetTimestamp()
                });
            }
            else
            {
                provider.ExecuteQueryNoResult($"UPDATE guardian_mission_completion SET progress = progress + {provider.Parameter} WHERE mission_id = {provider.Parameter} AND set_id = {provider.Parameter} AND open_day = {provider.Parameter} AND id = {provider.Parameter}", progress, mission.id, mission.setID, mission.openDay, activeMission.Id);
            }
        }
    }
}