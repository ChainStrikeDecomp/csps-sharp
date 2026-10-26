using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class FriendshipPointSend : GenericHandler<FriendshipPointSendRequest, FriendshipPointSendResponse>
    {
        public override async Task<AbstractResponse<FriendshipPointSendResponse>> HandleRequest(AbstractRequest<FriendshipPointSendRequest> request, AbstractDataProvider provider)
        {
            var result = new FriendshipPointSendResponse();

            var allFriends = (await UserManager.GetFriends(request.Token.User_Id, provider)).Where(x => x.IsAccepted);

            foreach(var friendId in request.Data.Params.FriendUserIdList)
            {
                if (!allFriends.Any(x => x.SenderId == friendId || x.ReceiverId == friendId))
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.FRIENDSHIP_NOT_EXIST
                    };
                }

                var connection = await UserManager.GetFriendConnection(request.Token.User_Id, friendId, provider);
                var lastSendTime = connection == null ? 0 : connection.LastSendTime;

                if (lastSendTime < CSPSUtil.GetMidnightTimestamp())
                {
                    await UserManager.AddRewardToMailbox(friendId, new()
                    {
                        type = ItemConstants.GOODS_FRIENDSHIP_POINT,
                        output = 0,
                        value = 10
                    }, ItemConstants.MAIL_TYPE_NONE, provider, sender: request.Token.User_Id, description: "letter_present_001");
                    await UserManager.UpdateFriendLastSend(request.Token.User_Id, friendId, provider);
                }

                await QuestManager.AddQuestProgressWithType(
                    friendId, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_RECEIVE_FP
                );
            }

            await QuestManager.AddQuestProgressWithType(
                request.Token.User_Id, request.Data.Params.FriendUserIdList.Count, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_SEND_FP
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}