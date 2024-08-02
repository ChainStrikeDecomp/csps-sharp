using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetUserNickName : GenericHandler<SetUserNickNameRequest, SetUserNickNameResponse>
    {
        public override AbstractResponse<SetUserNickNameResponse> HandleRequest(AbstractRequest<SetUserNickNameRequest> request, AbstractDataProvider provider)
        {
            if (string.IsNullOrEmpty(request.Data.Params.Nickname))
            {
                return new()
                {
                    ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.API_PARAM_DATA_EMPTY
                };
            }

            if (UserManager.IsNickNameInUse(request.Data.Params.Nickname, provider))
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.NICKNAME_ALREADY_EXISTS
                };
            }

            UserManager.SetUserNickName(request.Token.User_Id, request.Data.Params.Nickname, provider);

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    Nickname = request.Data.Params.Nickname
                }
            };
        }
    }
}