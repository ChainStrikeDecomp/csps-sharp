using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class FriendAddList : GenericHandler<FriendAddListRequest, FriendAddListResponse>
    {
        public override async Task<AbstractResponse<FriendAddListResponse>> HandleRequest(AbstractRequest<FriendAddListRequest> request, AbstractDataProvider provider)
        {
            var result = new FriendAddListResponse();
            result.SendFriendList = new();
            result.RecommendFriendList = new();

            var friendDetails = await UserManager.GetFriends(request.Token.User_Id, provider);
            var sentDetails = friendDetails.Where(x => !x.IsAccepted && x.SenderId == request.Token.User_Id);
            foreach (var friend in sentDetails)
            {
                var friendUserId = request.Token.User_Id == friend.SenderId ? friend.ReceiverId : friend.SenderId;
                var userDetails = await UserManager.GetGameUserByUserID(friendUserId, provider);
                var hiveDetails = await UserManager.GetHiveUser(userDetails.HiveID, provider);
                var guildDetails = await GuildManager.GetGuildInfoByUserID(friendUserId, provider);

                var friendObj = FriendObj.FromUser(new(hiveDetails, userDetails), guildDetails);
                var friendData = await UserManager.GetFriendConnection(request.Token.User_Id, friendUserId, provider);
                friendObj.FpLastSendTime = friendData == null ? 0 : friendData.LastSendTime;

                result.SendFriendList.Add(friendObj);
            }

            // randomly sample users with recent login timestamps
            var userList = await UserManager.SampleUsers(request.Token.User_Id, provider);
            foreach (var userDetails in userList)
            {
                // skip any users with existing requests to or from you.
                if (friendDetails.Any(x => x.ReceiverId == userDetails.UserID || x.SenderId == userDetails.UserID)) continue;
                var hiveDetails = await UserManager.GetHiveUser(userDetails.HiveID, provider);
                var guildDetails = await GuildManager.GetGuildInfoByUserID(userDetails.UserID, provider);

                var friendObj = FriendObj.FromUser(new(hiveDetails, userDetails), guildDetails);
                friendObj.FpLastSendTime = 0;
                result.RecommendFriendList.Add(friendObj);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}