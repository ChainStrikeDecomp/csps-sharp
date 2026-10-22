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
        public override AbstractResponse<CollectionBoardWriteResponse> HandleRequest(AbstractRequest<CollectionBoardWriteRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionBoardWriteResponse();

            var postID = UserManager.UpdateCollectionBoardPosting(request.Token.User_Id, request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.Comment, request.Data.Params.CharUID, provider);
            UserManager.UpdateCollectionBoardLike(request.Token.User_Id, postID, true, provider);

            var postings = UserManager.GetCollectionBoardPostings(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, 0, provider);
            var likes = UserManager.GetCollectionBoardLikes(request.Token.User_Id, provider);
            result.CollectionBoardList = CollectionBoardObj.FromInfo(postings, likes);

            result.IsEnd = UserManager.GetCollectionBoardEnd(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, provider) == (postings.LastOrDefault()?.PostID ?? 0);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}