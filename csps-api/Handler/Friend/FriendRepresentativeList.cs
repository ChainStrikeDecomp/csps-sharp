using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class FriendRepresentativeList : GenericHandler<FriendRepresentativeListRequest, FriendRepresentativeListResponse>
    {
        public override async Task<AbstractResponse<FriendRepresentativeListResponse>> HandleRequest(AbstractRequest<FriendRepresentativeListRequest> request, AbstractDataProvider provider)
        {
            var result = new FriendRepresentativeListResponse();
            result.FriendRepresentativeList = new();

            var friendData = (await UserManager.GetFriends(request.Token.User_Id, provider)).Where(x => x.IsAccepted);

            foreach(var friend in friendData)
            {
                var friendUserId = request.Token.User_Id == friend.SenderId ? friend.ReceiverId : friend.SenderId;
                var friendUser = await UserManager.GetGameUserByUserID(friendUserId, provider);
                var friendDetail = await UserManager.GetFriendConnection(request.Token.User_Id, friendUserId, provider);
                var representative = await CharacterManager.GetCharacterByID(friendUser.Representative, provider);

                var equipmentDetail = await CharacterManager.GetCharacterEquipment(representative.UID, provider);
                var equipmentList = (await EquipmentManager.GetEquipmentByUserID(friendUserId, provider)).Where(x => x.UseCharUID == representative.UID);
                foreach (var equipment in equipmentList)
                {
                    equipment.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipment.UID, provider));
                }

                // TODO: under what conditions does this go to CANNOT_USE? limit on uses?
                var friendState = friendDetail.LastRepTime < CSPSUtil.GetMidnightTimestamp() ? FriendConstants.FRIEND_REP_FREE_USE : FriendConstants.FRIEND_REP_PAY_USE;
                var costumes = await UserManager.GetAllCostumes(friendUserId, provider);

                result.FriendRepresentativeList.Add(new()
                {
                    UserId = friendUserId,
                    Nickname = friendUser.Nickname,
                    State = friendState,
                    Char = RequestExtension.CharacterObjFromCharacterInfo(representative),
                    CharEquipment = CharacterEquipmentObj.FromEquipmentList(representative.UID, equipmentDetail),
                    CostumeList = CharacterCostumeObj.FromCostumeInfo(costumes),
                    EquipmentList = equipmentList.ToList()
                });
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}