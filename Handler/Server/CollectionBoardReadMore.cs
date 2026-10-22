using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CollectionBoardReadMore : GenericHandler<CollectionBoardReadMoreRequest, CollectionBoardReadMoreResponse>
    {
        public override AbstractResponse<CollectionBoardReadMoreResponse> HandleRequest(AbstractRequest<CollectionBoardReadMoreRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionBoardReadMoreResponse();

            var postings = UserManager.GetCollectionBoardPostings(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, request.Data.Params.LastIdx, provider);
            var likes = UserManager.GetCollectionBoardLikes(request.Token.User_Id, provider);
            result.CollectionBoardList = CollectionBoardObj.FromInfo(postings, likes);

            result.IsEnd = UserManager.GetCollectionBoardEnd(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, provider) == (postings.LastOrDefault()?.PostID ?? 0);
            result.TotalNumPeople = UserManager.GetCollectionBoardCount(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, provider);

            result.AvgGrade = UserManager.GetCollectionBoardGrade(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, provider);

            var myPosting = UserManager.GetMyBoardRating(request.Token.User_Id, request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, provider);
            result.GiveGrade = myPosting?.Grade ?? 0;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}