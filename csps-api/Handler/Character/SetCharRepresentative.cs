using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharRepresentative : GenericHandler<SetCharRepresentativeRequest, SetCharRepresentativeResponse>
    {
        public override AbstractResponse<SetCharRepresentativeResponse> HandleRequest(AbstractRequest<SetCharRepresentativeRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharRepresentativeResponse();

            var character = CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            UserManager.UpdateRepresentativeID(request.Token.User_Id, request.Data.Params.Uid, provider);

            var gameUser = UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            result.UserData = new CombinedUserInfo(UserManager.GetHiveUser(gameUser.HiveID, provider), gameUser);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}