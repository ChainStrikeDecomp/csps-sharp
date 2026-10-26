using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetGuildUser : GenericHandler<GetGuildUserRequest, GetGuildUserResponse>
    {
        public override async Task<AbstractResponse<GetGuildUserResponse>> HandleRequest(AbstractRequest<GetGuildUserRequest> request, AbstractDataProvider provider)
        {
            var result = new GetGuildUserResponse();

            var userDetails = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var hiveDetails = await UserManager.GetHiveUser(userDetails.HiveID, provider);
            result.GuildUser = new GuildUserInfo(new(hiveDetails, userDetails), await GuildManager.GetGuildInfoByUserID(userDetails.UserID, provider));

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}