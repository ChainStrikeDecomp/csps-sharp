using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharRepresentative : GenericHandler<SetCharRepresentativeRequest, SetCharRepresentativeResponse>
    {
        public override async Task<AbstractResponse<SetCharRepresentativeResponse>> HandleRequest(AbstractRequest<SetCharRepresentativeRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharRepresentativeResponse();

            var character = await CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            await UserManager.UpdateRepresentativeID(request.Token.User_Id, request.Data.Params.Uid, provider);

            var gameUser = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            result.UserData = new CombinedUserInfo(await UserManager.GetHiveUser(gameUser.HiveID, provider), gameUser);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}