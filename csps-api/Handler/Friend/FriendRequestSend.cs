using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class FriendRequestSend : GenericHandler<FriendRequestSendRequest, FriendRequestSendResponse>
    {
        public override async Task<AbstractResponse<FriendRequestSendResponse>> HandleRequest(AbstractRequest<FriendRequestSendRequest> request, AbstractDataProvider provider)
        {
            var result = new FriendRequestSendResponse();
            var friendData = await UserManager.GetFriends(request.Token.User_Id, provider);

            if (request.Data.Params.TargetUserId != 0)
            {
                if (friendData.Any(x => x.SenderId == request.Data.Params.TargetUserId || x.ReceiverId == request.Data.Params.TargetUserId))
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_ALREADY_EXIST_SEND
                    };
                }
                var targetUser = await UserManager.GetGameUserByUserID(request.Data.Params.TargetUserId, provider);
                await UserManager.AddFriendRequest(request.Token.User_Id, targetUser.UserID, provider);
            }
            else if (!string.IsNullOrEmpty(request.Data.Params.TargetNickname))
            {
                var targetUser = await UserManager.GetGameUserByNickname(request.Data.Params.TargetNickname, provider);
                if (targetUser == null)
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_USER_DATA_NOT_EXIST
                    };
                }
                if (friendData.Any(x => x.SenderId == targetUser.UserID || x.ReceiverId == targetUser.UserID))
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_ALREADY_EXIST_SEND
                    };
                }
                await UserManager.AddFriendRequest(request.Token.User_Id, targetUser.UserID, provider);
            }

            // grant quest progress
            await QuestManager.AddQuestProgressWithType(
                request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_SEND_FRIEND_REQUEST
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}