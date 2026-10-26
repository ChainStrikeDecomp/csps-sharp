using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CollectionInfo : GenericHandler<CollectionInfoRequest, CollectionInfoResponse>
    {
        public override async Task<AbstractResponse<CollectionInfoResponse>> HandleRequest(AbstractRequest<CollectionInfoRequest> request, AbstractDataProvider provider)
        {
            var targetUser = request.Data.Params.UserID == 0 ? request.Token.User_Id : request.Data.Params.UserID;
            var collected = await CharacterManager.GetCollectionInfo(targetUser, provider);

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    CharacterIdList = collected.Select(x => x.ID).ToList()
                }
            };
        }
    }
}