using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetUserNickName : GenericHandler<SetUserNickNameRequest, SetUserNickNameResponse>
    {
        public override async Task<AbstractResponse<SetUserNickNameResponse>> HandleRequest(AbstractRequest<SetUserNickNameRequest> request, AbstractDataProvider provider)
        {
            if (string.IsNullOrEmpty(request.Data.Params.Nickname))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Did not provide a nickname to be applied."
                };
            }

            if (await UserManager.IsNickNameInUse(request.Data.Params.Nickname, provider))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Nickname {request.Data.Params.Nickname} is already in use by another user."
                };
            }

            await UserManager.SetUserNickName(request.Token.User_Id, request.Data.Params.Nickname, provider);

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = new()
                {
                    Nickname = request.Data.Params.Nickname
                }
            };
        }
    }
}