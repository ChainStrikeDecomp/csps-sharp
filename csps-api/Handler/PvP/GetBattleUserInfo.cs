using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetBattleUserInfo : GenericHandler<GetBattleUserInfoRequest, GetBattleUserInfoResponse>
    {
        public override async Task<AbstractResponse<GetBattleUserInfoResponse>> HandleRequest(AbstractRequest<GetBattleUserInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new GetBattleUserInfoResponse();

            var season = (await BattleManager.GetActiveBattleSeasons(provider)).First(x => x.ID == 2);
            await BattleManager.EnsurePlayerBattleData(request.Token.User_Id, season.Idx, provider);
            await BattleManager.EnsurePlayerBattleData(request.Data.Params.BattleUserID, season.Idx, provider);

            var progress = await BattleManager.GetBattleRankUser(request.Data.Params.BattleUserID, season.Idx, provider);

            result.CharCollectionRangeList = new();
            result.BattleCharInfoList = new();

            var collection = await CharacterManager.GetCollectionInfo(request.Data.Params.BattleUserID, provider);
            var collectionRange = new Dictionary<int, List<int>>();
            foreach (var coll in collection)
            {
                var characterDetail = CSVManager.Characters[coll.ID];
                collectionRange.TryAdd(characterDetail.groupId, new());
                if (!collectionRange[characterDetail.groupId].Contains(characterDetail.baseCharacterId))
                    collectionRange[characterDetail.groupId].Add(characterDetail.baseCharacterId);
            }

            foreach (var group in collectionRange)
            {
                result.CharCollectionRangeList.Add(new()
                {
                    CharGroupId = group.Key,
                    CollectionRange = group.Value,
                    UserId = request.Data.Params.BattleUserID
                });
            }

            var defenseDeck = await BattleManager.GetDefenseBattleDeck(request.Data.Params.BattleUserID, provider);
            var placements = await BattleManager.GetBattlePlacements(request.Data.Params.BattleUserID, defenseDeck.DeckID, provider);

            var nexus = placements.FirstOrDefault(x => x.CharacterType == EPvPCharacterType.NEXUS);
            if (nexus != null)
            {
                var nexusDetail = await NexusManager.GetNexusInfoByUserID(request.Data.Params.BattleUserID, provider);
                var nexusInfo = new CombinedNexusInfo(nexusDetail, await NexusManager.GetNexusBuffsByNexusUID(nexusDetail.UID, provider));

                result.BattleNexusInfo = new()
                {
                    DeckLocation = BattleDeckObj.FromInfo(nexus),
                    Nexus = nexusInfo
                };
            }

            foreach (var placement in placements.Where(x => x.CharacterType == EPvPCharacterType.CHARACTER))
            {
                var character = await CharacterManager.GetCharacterByID(placement.CharacterID, provider);
                if (character == null) continue;

                var costume = await EquipmentManager.GetCharacterCostume(placement.CharacterID, provider);
                var equipment = await EquipmentManager.GetEquipmentByCharacterID(placement.CharacterID, provider);
                foreach (var equip in equipment)
                {
                    equip.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equip.UID, provider));
                }

                result.BattleCharInfoList.Add(new()
                {
                    DeckLocation = BattleDeckObj.FromInfo(placement),
                    Char = RequestExtension.CharacterObjFromCharacterInfo(character),
                    Equipment = equipment,
                    CostumeList = costume != null ? new() { CharacterCostumeObj.FromCostumeInfo(await EquipmentManager.GetCostumeByID(costume.CostumeId, provider)) } : new()
                });
            }

            var gameUser = await UserManager.GetGameUserByUserID(request.Data.Params.BattleUserID, provider);
            result.UserInfo = new CombinedUserInfo(await UserManager.GetHiveUser(gameUser.HiveID, provider), gameUser);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}