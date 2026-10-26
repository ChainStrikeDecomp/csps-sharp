using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CollectionBoardLike : GenericHandler<CollectionBoardLikeRequest, CollectionBoardLikeResponse>
    {
        public override async Task<AbstractResponse<CollectionBoardLikeResponse>> HandleRequest(AbstractRequest<CollectionBoardLikeRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionBoardLikeResponse();

            await UserManager.UpdateCollectionBoardLike(request.Token.User_Id, request.Data.Params.BoardIdx, true, provider);

            var postings = await UserManager.GetCollectionBoardPostings(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, 0, provider);
            var likes = await UserManager.GetCollectionBoardLikes(request.Token.User_Id, provider);
            result.CollectionBoardList = CollectionBoardObj.FromInfo(postings, likes);

            result.LikeCount = await UserManager.GetCollectionBoardLikeCount(request.Data.Params.BoardIdx, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}