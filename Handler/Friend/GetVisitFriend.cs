using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetVisitFriend : GenericHandler<GetVisitFriendRequest, GetVisitFriendResponse>
    {
        public override AbstractResponse<GetVisitFriendResponse> HandleRequest(AbstractRequest<GetVisitFriendRequest> request, AbstractDataProvider provider)
        {
            var result = new GetVisitFriendResponse();
            var friendId = request.Data.Params.VisitUserId;

            // for some insane reason this endpoint is overloaded to reload costumes after equip.
            if (request.Token.User_Id == friendId)
            {
                result.CostumeList = CharacterCostumeObj.FromCostumeInfo(UserManager.GetAllCostumes(request.Token.User_Id, provider));
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                    Result = result
                };
            }

            if (!UserManager.AreUsersFriends(request.Token.User_Id, friendId, provider))
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.FRIENDSHIP_NOT_EXIST
                };
            }

            var gameUser = UserManager.GetGameUserByUserID(friendId, provider);
            result.UserInfo = new CombinedUserInfo(UserManager.GetHiveUser(gameUser.HiveID, provider), gameUser);
            result.CharList = CharacterObj.FromCharacterInfo(CharacterManager.GetCharacters(gameUser.UserID, provider));

            var equipmentList = EquipmentManager.GetEquipmentByUserID(gameUser.UserID, provider);
            foreach (var equipment in equipmentList)
            {
                equipment.SetSubProperties(EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipment.UID, provider));
            }
            result.TotalEquipmentList = equipmentList;
            result.CharEquipmentList = CharacterManager.GetCharacterEquipmentByUserID(gameUser.UserID, provider);

            result.CostumeList = CharacterCostumeObj.FromCostumeInfo(UserManager.GetAllCostumes(gameUser.UserID, provider));

            var nexus = NexusManager.GetNexusInfoByUserID(gameUser.UserID, provider);
            result.Nexus = new CombinedNexusInfo(nexus, NexusManager.GetNexusBuffsByNexusUID(nexus.UID, provider));

            var collection = CharacterManager.GetCollectionInfo(gameUser.UserID, provider);
            var collectionRange = new Dictionary<int, List<int>>();
            foreach(var coll in collection)
            {
                var characterDetail = CSVManager.Characters[coll.ID];
                collectionRange.TryAdd(characterDetail.groupId, new());
                if (!collectionRange[characterDetail.groupId].Contains(characterDetail.baseCharacterId))
                    collectionRange[characterDetail.groupId].Add(characterDetail.baseCharacterId);
            }

            result.CharCollectionRangeList = new();
            foreach(var group in collectionRange)
            {
                result.CharCollectionRangeList.Add(new()
                {
                    CharGroupId = group.Key,
                    CollectionRange = group.Value,
                    UserId = gameUser.UserID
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