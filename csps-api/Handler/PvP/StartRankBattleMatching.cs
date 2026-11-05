using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.ComponentModel;

namespace CSPS.Handler
{
    public class StartRankBattleMatching : GenericHandler<StartRankBattleMatchingRequest, StartRankBattleMatchingResponse>
    {
        public override async Task<AbstractResponse<StartRankBattleMatchingResponse>> HandleRequest(AbstractRequest<StartRankBattleMatchingRequest> request, AbstractDataProvider provider)
        {
            var result = new StartRankBattleMatchingResponse();

            var season = (await BattleManager.GetActiveBattleSeasons(provider)).First(x => x.ID == 2);
            await BattleManager.EnsurePlayerBattleData(request.Token.User_Id, season.Idx, provider);

            var nextOpponentID = await BattleManager.GetNextOpponent(request.Token.User_Id, season.Idx, provider);
            if (nextOpponentID == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There are no players you can match against for battle."
                };
            }

            var progress = await BattleManager.GetBattleRankUser(nextOpponentID, season.Idx, provider);
            var opponentDetail = new BattleData()
            {
                UserID = (int)nextOpponentID,
                Nickname = progress.Nickname,
                Rank = progress.Rank,
                Score = progress.Score,
                Level = progress.Level,
                BattleState = EPvPBattleResultType.NONE,
                GuildName = progress.GuildName,
                CharCollectionRangeList = new(),
                BattleCharInfoList = new(),
                BattleNexusInfo = null
            };

            var collection = await CharacterManager.GetCollectionInfo(nextOpponentID, provider);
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
                opponentDetail.CharCollectionRangeList.Add(new()
                {
                    CharGroupId = group.Key,
                    CollectionRange = group.Value,
                    UserId = nextOpponentID
                });
            }

            var defenseDeck = await BattleManager.GetDefenseBattleDeck(nextOpponentID, provider);
            var placements = await BattleManager.GetBattlePlacements(nextOpponentID, defenseDeck.DeckID, provider);

            var nexus = placements.FirstOrDefault(x => x.CharacterType == EPvPCharacterType.NEXUS);
            if (nexus != null)
            {
                var nexusDetail = await NexusManager.GetNexusInfoByUserID(nextOpponentID, provider);
                var nexusInfo = new CombinedNexusInfo(nexusDetail, await NexusManager.GetNexusBuffsByNexusUID(nexusDetail.UID, provider));

                opponentDetail.BattleNexusInfo = new()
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

                opponentDetail.BattleCharInfoList.Add(new()
                {
                    DeckLocation = BattleDeckObj.FromInfo(placement),
                    Char = RequestExtension.CharacterObjFromCharacterInfo(character),
                    Equipment = equipment,
                    CostumeList = costume != null ? new() { CharacterCostumeObj.FromCostumeInfo(await EquipmentManager.GetCostumeByID(costume.CostumeId, provider)) } : new()
                });
            }

            result.BattleListData = new() { { nextOpponentID, opponentDetail }  };

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}