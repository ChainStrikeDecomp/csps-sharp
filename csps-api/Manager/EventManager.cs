using CSPS.Data.DBO;
using CSPS.Shared;
using System.Security.Claims;

namespace CSPS.Manager
{
    public class EventManager
    {
        public static async Task<List<EventProgressInfo>> GetEventPointProgress(long userID, int eventID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<EventProgressInfo>($"SELECT * FROM event_progress WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter}", userID, eventID);
        }

        public static async Task<EventProgressInfo?> GetEventPointProgress(long userID, int eventID, int pointID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<EventProgressInfo>($"SELECT * FROM event_progress WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND point_id = {provider.Parameter}", userID, eventID, pointID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task<List<EventQuestInfo>> GetEventQuestProgress(long userID, int eventID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<EventQuestInfo>($"SELECT * FROM event_quests WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter}", userID, eventID);
        }

        public static async Task<EventQuestInfo?> GetEventQuestProgress(long userID, int eventID, int questID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<EventQuestInfo>($"SELECT * FROM event_quests WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND quest_id = {provider.Parameter}", userID, eventID, questID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task<List<EventClaimInfo>> GetEventRewardProgress(long userID, int eventID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<EventClaimInfo>($"SELECT * FROM event_tracking WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter}", userID, eventID);
        }

        public static async Task<List<EventExtraDataInfo>> GetEventExtraData(long userID, int eventID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<EventExtraDataInfo>($"SELECT * FROM event_extra_data WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter}", userID, eventID);
        }

        public static async Task<EventExtraDataInfo?> GetEventExtraData(long userID, int eventID, int dataID, string key, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<EventExtraDataInfo>($"SELECT * FROM event_extra_data WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND tracking_id = {provider.Parameter} AND data_key = {provider.Parameter}", userID, eventID, dataID, key);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task DeleteEventExtraData(long userID, int eventID, int dataID, string key, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"DELETE FROM event_extra_data WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND tracking_id = {provider.Parameter} AND data_key = {provider.Parameter}", userID, eventID, dataID, key);
        }

        public static async Task SetEventExtraData(long userID, int eventID, int dataID, string key, string value, AbstractDataProvider provider)
        {
            if (await GetEventExtraData(userID, eventID, dataID, key, provider) == null)
            {
                await provider.Insert("event_extra_data", new EventExtraDataInfo()
                {
                    UserID = userID,
                    EventID = eventID,
                    TrackingID = dataID,
                    DataKey = key,
                    DataValue = value
                });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE event_extra_data SET data_value = {provider.Parameter} WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND tracking_id = {provider.Parameter} AND data_key = {provider.Parameter}", value, userID, eventID, dataID, key);
            }
        }

        public static async Task SetEventExtraData(long userID, int eventID, int dataID, string key, int value, AbstractDataProvider provider)
            => await SetEventExtraData(userID, eventID, dataID, key, value.ToString(), provider);

        public static async Task<EventClaimInfo?> GetEventRewardProgress(long userID, int eventID, int claimID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<EventClaimInfo>($"SELECT * FROM event_tracking WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND claim_id = {provider.Parameter}", userID, eventID, claimID);
            if (results.Count == 0) return null;
            return results[0];
        }

        public static async Task ClaimEventReward(long userID, int eventID, int claimID, AbstractDataProvider provider)
        {
            if (await GetEventRewardProgress(userID, eventID, claimID, provider) == null)
            {
                await provider.Insert<EventClaimInfo>("event_tracking", new()
                {
                    UserID = userID,
                    EventID = eventID,
                    ClaimID = claimID,
                    ClaimCount = 1
                });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE event_tracking SET claim_count = claim_count + 1 WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND claim_id = {provider.Parameter}", userID, eventID, claimID);
            }
        }

        public static async Task AddEventPoints(long userID, int eventID, int pointID, int count, AbstractDataProvider provider)
        {
            if (await GetEventPointProgress(userID, eventID, pointID, provider) == null)
            {
                await provider.Insert<EventProgressInfo>("event_progress", new()
                {
                    UserID = userID,
                    EventID = eventID,
                    PointID = pointID,
                    PointCount = count,
                    TotalPointCount = count,
                    UpdateTime = CSPSUtil.GetTimestamp()
                });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE event_progress SET point_count = point_count + {provider.Parameter}, total_point_count = total_point_count + {provider.Parameter} WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND point_id = {provider.Parameter}", count, count, userID, eventID, pointID);
            }
        }

        public static async Task SubtractEventPoints(long userID, int eventID, int pointID, int count, AbstractDataProvider provider)
        {
            await provider.ExecuteQueryNoResult($"UPDATE event_progress SET point_count = point_count - {provider.Parameter} WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND point_id = {provider.Parameter}", count, userID, eventID, pointID);
        }

        public static async Task<EventClaimInfo> GetEventClaim(long userID, int eventID, int claimID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<EventClaimInfo>($"SELECT * FROM event_tracking WHERE user_id = {provider.Parameter} AND event_id = {provider.Parameter} AND claim_id = {provider.Parameter}", userID, eventID, claimID);
            if (results.Count == 0) return new();
            return results[0];
        }
    }
}