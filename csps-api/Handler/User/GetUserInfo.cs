using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetUserInfo : GenericHandler<GetUserInfoRequest, GetUserInfoResponse>
    {
        public override async Task<AbstractResponse<GetUserInfoResponse>> HandleRequest(AbstractRequest<GetUserInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new GetUserInfoResponse();

            var user = await UserManager.GetGameUserByUserID(request.Data.Params.TargetUserId, provider);
            var hive = await UserManager.GetHiveUser(user.HiveID, provider);
            var guild = await GuildManager.GetGuildInfoByUserID(request.Data.Params.TargetUserId, provider);

            result.UserInfo = new(hive, user);
            result.Representative = user.RepresentativeId;
            result.BattleScore = 0; // TODO: arena score
            result.GuildName = guild.GuildName;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}