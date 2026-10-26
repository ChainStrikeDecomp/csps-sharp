using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class AttendanceReward : GenericHandler<AttendanceRewardRequest, AttendanceRewardResponse>
    {
        public override async Task<AbstractResponse<AttendanceRewardResponse>> HandleRequest(AbstractRequest<AttendanceRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new AttendanceRewardResponse();
            result.Popup = false;

            var timestamp = DateTime.UtcNow;
            var attendanceData = await UserManager.GetAttendanceDataForMonth(request.Token.User_Id, timestamp.Month, timestamp.Year, provider);
            if (attendanceData.Count > 0)
            {
                var recentAttendance = attendanceData.MaxBy(x => x.StartTime);
                if (recentAttendance != null && !recentAttendance.RewardReceived)
                {
                    result.Popup = true;
                    result.Day = recentAttendance.Day;
                    await UserManager.CompleteAttendanceData(request.Token.User_Id, recentAttendance.Day, timestamp.Month, timestamp.Year, provider);
                }
            }
            
            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}