using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CollectionBoardDelete : GenericHandler<CollectionBoardDeleteRequest, CollectionBoardDeleteResponse>
    {
        public override AbstractResponse<CollectionBoardDeleteResponse> HandleRequest(AbstractRequest<CollectionBoardDeleteRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionBoardDeleteResponse();

            var posting = UserManager.GetCollectionBoardPosting(request.Data.Params.BoardIdx, provider);
            if (posting == null || posting.UserID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "The current user does not own this post."
                };
            }

            UserManager.DeleteCollectionBoardPosting(request.Data.Params.BoardIdx, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}