using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CollectionBoardWrite : GenericHandler<CollectionBoardWriteRequest, CollectionBoardWriteResponse>
    {
        public override async Task<AbstractResponse<CollectionBoardWriteResponse>> HandleRequest(AbstractRequest<CollectionBoardWriteRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionBoardWriteResponse();

            var postID = await UserManager.UpdateCollectionBoardPosting(request.Token.User_Id, request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.Comment, request.Data.Params.CharUID, provider);
            await UserManager.UpdateCollectionBoardLike(request.Token.User_Id, postID, true, provider);

            var postings = await UserManager.GetCollectionBoardPostings(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, 0, provider);
            var likes = await UserManager.GetCollectionBoardLikes(request.Token.User_Id, provider);
            result.CollectionBoardList = CollectionBoardObj.FromInfo(postings, likes);

            result.IsEnd = await UserManager.GetCollectionBoardEnd(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, provider) == (postings.LastOrDefault()?.PostID ?? 0);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}