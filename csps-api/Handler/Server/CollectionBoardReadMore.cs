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
        public override async Task<AbstractResponse<CollectionBoardReadMoreResponse>> HandleRequest(AbstractRequest<CollectionBoardReadMoreRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionBoardReadMoreResponse();

            var postings = await UserManager.GetCollectionBoardPostings(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, request.Data.Params.LastIdx, provider);
            var likes = await UserManager.GetCollectionBoardLikes(request.Token.User_Id, provider);
            result.CollectionBoardList = CollectionBoardObj.FromInfo(postings, likes);

            result.IsEnd = await UserManager.GetCollectionBoardEnd(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.SortType, provider) == (postings.LastOrDefault()?.PostID ?? 0);
            result.TotalNumPeople = await UserManager.GetCollectionBoardCount(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, provider);

            result.AvgGrade = await UserManager.GetCollectionBoardGrade(request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, provider);

            var myPosting = await UserManager.GetMyBoardRating(request.Token.User_Id, request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, provider);
            result.GiveGrade = myPosting?.Grade ?? 0;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}