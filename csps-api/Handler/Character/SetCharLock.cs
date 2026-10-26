using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharLock : GenericHandler<SetCharLockRequest, SetCharLockResponse>
    {
        public override async Task<AbstractResponse<SetCharLockResponse>> HandleRequest(AbstractRequest<SetCharLockRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharLockResponse();

            var character = await CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            var targetLock = !character.Locked;
            await CharacterManager.SetCharacterLockStatus(request.Data.Params.Uid, targetLock, provider);
            character.Locked = targetLock;
            result.Char = RequestExtension.CharacterObjFromCharacterInfo(character);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}