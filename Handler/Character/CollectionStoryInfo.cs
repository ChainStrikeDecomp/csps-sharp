using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CollectionStoryInfo : GenericHandler<CollectionStoryInfoRequest, CollectionStoryInfoResponse>
    {
        public override AbstractResponse<CollectionStoryInfoResponse> HandleRequest(AbstractRequest<CollectionStoryInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionStoryInfoResponse();

            var collectionList = CharacterManager.GetCollectionInfo(request.Token.User_Id, provider);
            var pendingRewards = UserManager.GetPendingCollectionRewards(request.Token.User_Id, provider);
            var collectedRewards = UserManager.GetOwnedCollectionRewards(request.Token.User_Id, provider);

            result.CharacterGroupList = [.. collectionList.Select(x => CSVManager.Characters[x.ID].groupId).Distinct()];
            // FYI: this is very likely mangled as we haven't decomped UI_Collection yet, so we don't know what State means.
            result.CharCollectionStoryList =
            [
                .. collectedRewards.Select(x => new CollectionStoryObj() { ID = x.CollectionID, State = 1 }),
                .. pendingRewards.Select(x => new CollectionStoryObj() { ID = x.CollectionID, State = 0 }),
            ];

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}