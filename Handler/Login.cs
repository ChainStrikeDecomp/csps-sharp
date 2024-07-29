using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class Login
    {
        public static AbstractResponse<LoginResponse> HandleRequest(AbstractRequest<LoginRequest> request, AbstractDataProvider provider)
        {
            // handle authentication/token-exchange
            // this new game token will be sent back to the client as the new access token.
            var gameToken = AuthManager.DoAuthExchange(request.Data.Params.AccessToken);
            if (AuthManager.GetHiveUserFromToken(request.Data.Params.AccessToken) != request.Data.Params.UserID)
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.AUTH_V4_ERROR
                };
            }

            // create or update Hive and Game users
            UserManager.CreateOrUpdateHiveUser(new(request.Data.Params), provider);
            UserManager.CreateOrUpdateGameUser(new(request.Data.Params), provider);

            var userInfo = new CombinedUserInfo(UserManager.GetHiveUser(request.Data.Params.UserID, provider), UserManager.GetGameUserByHiveID(request.Data.Params.UserID, provider));
            var guildInfo = new GuildUserInfo(userInfo, GuildManager.GetGuildInfoByUserID(request.Data.Params.UserID, provider));
            var characters = CharacterManager.GetCharacters(request.Data.Params.UserID, provider);
            var dungeonLimits = DungeonManager.GetUserDungeonLimits(request.Data.Params.UserID, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    UserInfo = userInfo,
                    GuildUser = guildInfo,
                    CharList = characters,
                    DungeonEnterLimitList = dungeonLimits,

                }
            };
        }
    }
}