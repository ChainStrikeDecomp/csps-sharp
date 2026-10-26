using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetCharList : GenericHandler<GetCharListRequest, GetCharListResponse>
    {
        public override async Task<AbstractResponse<GetCharListResponse>> HandleRequest(AbstractRequest<GetCharListRequest> request, AbstractDataProvider provider)
        {
            var result = new GetCharListResponse();

            result.CharList = RequestExtension.CharacterObjFromCharacterInfo(await CharacterManager.GetCharacters(request.Token.User_Id, provider));

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}