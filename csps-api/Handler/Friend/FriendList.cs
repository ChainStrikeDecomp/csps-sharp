using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class FriendList : GenericHandler<FriendListRequest, FriendListResponse>
    {
        public override async Task<AbstractResponse<FriendListResponse>> HandleRequest(AbstractRequest<FriendListRequest> request, AbstractDataProvider provider)
        {
            var result = new FriendListResponse();

            var friendDetails = await UserManager.GetFriends(request.Token.User_Id, provider);
            result.FriendRequestReceiveCount = await UserManager.GetReceivedFriendRequestCount(request.Token.User_Id, provider);

            result.FriendList = new();

            switch (request.Data.Params.Type)
            {
                case FriendConstants.FRIEND_TYPE_LIST:
                    friendDetails = friendDetails.Where(x => x.IsAccepted).ToList();
                    break;
                case FriendConstants.FRIEND_TYPE_RECEIVE:
                    friendDetails = friendDetails.Where(x => !x.IsAccepted && x.ReceiverId == request.Token.User_Id).ToList();
                    break;
                case FriendConstants.FRIEND_TYPE_SEND:
                    friendDetails = friendDetails.Where(x => !x.IsAccepted && x.SenderId == request.Token.User_Id).ToList();
                    break;
                case FriendConstants.FRIEND_TYPE_INVITE:
                    // invite not supported.
                    friendDetails = [];
                    break;
            }

            foreach(var friend in friendDetails)
            {
                var friendUserId = request.Token.User_Id == friend.SenderId ? friend.ReceiverId : friend.SenderId;
                var userDetails = await UserManager.GetGameUserByUserID(friendUserId, provider);
                var hiveDetails = await UserManager.GetHiveUser(userDetails.HiveID, provider);
                var guildDetails = await GuildManager.GetGuildInfoByUserID(friendUserId, provider);

                var friendObj = FriendObj.FromUser(new(hiveDetails, userDetails), guildDetails);
                var friendData = await UserManager.GetFriendConnection(request.Token.User_Id, friendUserId, provider);
                friendObj.FpLastSendTime = friendData == null ? 0 : friendData.LastSendTime;

                result.FriendList.Add(friendObj);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}