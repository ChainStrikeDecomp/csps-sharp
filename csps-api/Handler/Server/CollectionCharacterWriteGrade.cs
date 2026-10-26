using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CollectionCharacterWriteGrade : GenericHandler<CollectionCharacterWriteGradeRequest, CollectionCharacterWriteGradeResponse>
    {
        public override async Task<AbstractResponse<CollectionCharacterWriteGradeResponse>> HandleRequest(AbstractRequest<CollectionCharacterWriteGradeRequest> request, AbstractDataProvider provider)
        {
            var result = new CollectionCharacterWriteGradeResponse();

            await UserManager.UpdateCollectionBoardRating(request.Token.User_Id, request.Data.Params.CharGroup, request.Data.Params.AttackRangeID, request.Data.Params.Grade, provider);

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