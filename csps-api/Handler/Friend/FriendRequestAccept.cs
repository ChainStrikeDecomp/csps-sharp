using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class FriendRequestAccept : GenericHandler<FriendRequestAcceptRequest, FriendRequestAcceptResponse>
    {
        public override async Task<AbstractResponse<FriendRequestAcceptResponse>> HandleRequest(AbstractRequest<FriendRequestAcceptRequest> request, AbstractDataProvider provider)
        {
            var result = new FriendRequestAcceptResponse();

            var friends = await UserManager.GetFriends(request.Token.User_Id, provider);
            if (!friends.Any(x => x.SenderId == request.Data.Params.TargetUserId && x.ReceiverId == request.Token.User_Id && !x.IsAccepted))
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_NOT_EXIST
                };
            }

            await UserManager.AcceptFriendRequest(request.Data.Params.TargetUserId, request.Token.User_Id, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}