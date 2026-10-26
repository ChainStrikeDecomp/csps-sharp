using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Linq;

namespace CSPS.Handler
{
    public class GetSpecialAttendanceReward : GenericHandler<GetSpecialAttendanceRewardRequest, GetSpecialAttendanceRewardResponse>
    {
        public override async Task<AbstractResponse<GetSpecialAttendanceRewardResponse>> HandleRequest(AbstractRequest<GetSpecialAttendanceRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetSpecialAttendanceRewardResponse() { RewardList = new() };

            var timestamp = CSPSUtil.GetTimestamp();
            var attendanceData = await UserManager.GetSpecialAttendanceData(request.Token.User_Id, provider);

            // check if a pending reward exists
            var rewardData = attendanceData.FirstOrDefault(x => x.TypeId == request.Data.Params.TypeId && x.AttendanceDay == request.Data.Params.Day && x.StartTime < timestamp && !x.RewardReceived);
            if (rewardData == null || rewardData.StartTime == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"No pending special attendance reward exists to claim."
                };
            }

            // grant rewards from the package ID
            var rewardDetails = CSVManager.SpecialMissions.First(x => x.id == rewardData.TypeId && x.day == rewardData.AttendanceDay);
            var packageData = CSVManager.Packages.Where(x => x.id == rewardDetails.packageId);
            foreach(var reward in packageData)
            {
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == reward.rewardId).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                if (nextReward.value != 0)
                {
                    var insertedReward = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                    if (insertedReward != null)
                        result.RewardList.Add(new()
                        {
                            RewardId = nextReward.id,
                            ItemType = nextReward.type,
                            ItemId = nextReward.output,
                            ItemIndex = -1,
                            RewardItemObjList = insertedReward
                        });
                }
            }

            // complete the current attendance.
            await UserManager.CompleteSpecialAttendanceData(request.Token.User_Id, rewardData.TypeId, rewardData.AttendanceDay, provider);

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = result
            };
        }
    }
}