using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class FriendDelete : GenericHandler<FriendDeleteRequest, FriendDeleteResponse>
    {
        public override AbstractResponse<FriendDeleteResponse> HandleRequest(AbstractRequest<FriendDeleteRequest> request, AbstractDataProvider provider)
        {
            var result = new FriendDeleteResponse();

            var friendData = UserManager.GetFriends(request.Token.User_Id, provider);

            foreach(var friendId in request.Data.Params.TargetUserIdList)
            {
                if (!friendData.Any(x => x.SenderId == friendId || x.ReceiverId == friendId)) continue;

                switch (request.Data.Params.Type)
                {
                    case FriendConstants.DELETE_TYPE_REMOVE:
                        // bidirectional delete.
                        UserManager.DeleteFriend(request.Token.User_Id, friendId, provider);
                        UserManager.DeleteFriend(friendId, request.Token.User_Id, provider);
                        break;
                    case FriendConstants.DELETE_TYPE_REFUSE:
                        // delete only received requests.
                        UserManager.DeleteFriend(friendId, request.Token.User_Id, provider);
                        break;
                    case FriendConstants.DELETE_TYPE_CANCEL:
                        // delete only sent requests.
                        UserManager.DeleteFriend(request.Token.User_Id, friendId, provider);
                        break;
                }
            }

            return new ()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}