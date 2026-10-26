using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetDayDungeonInfo : GenericHandler<GetDayDungeonInfoRequest, GetDayDungeonInfoResponse>
    {
        public override async Task<AbstractResponse<GetDayDungeonInfoResponse>> HandleRequest(AbstractRequest<GetDayDungeonInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new GetDayDungeonInfoResponse();

            var dungeonDetail = await DungeonManager.GetDailyDungeonDetail(request.Token.User_Id, provider);
            if (dungeonDetail == null)
            {
                dungeonDetail = new()
                {
                    WinCount = 0,
                    ReceivedReward = false,
                    UpdateTime = CSPSUtil.GetMidnightTimestamp()
                };
            }
            result.DaydungeonDailyMissionObj = DailyDungeonMissionObj.FromInfo(dungeonDetail);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}