using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetBattleRankInfo : GenericHandler<GetBattleRankInfoRequest, GetBattleRankInfoResponse>
    {
        public override AbstractResponse<GetBattleRankInfoResponse> HandleRequest(AbstractRequest<GetBattleRankInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new GetBattleRankInfoResponse();

            var season = BattleManager.GetActiveBattleSeasons(provider).First(x => x.ID == 2);
            BattleManager.EnsurePlayerBattleData(request.Token.User_Id, season.Idx, provider);

            var guildData = GuildManager.GetGuildInfoByUserID(request.Token.User_Id, provider);
            
            result.MyRank = UserBattleRankObj.FromInfo(BattleManager.GetBattleRankProgress(request.Token.User_Id, season.Idx, provider));

            var grade = CSVManager.PvPGrades.FirstOrDefault(x => x.id == 2 && x.minScore <= result.MyRank.Score && x.maxScore >= result.MyRank.Score);
            if (grade == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"No PvP grade exists for score of {result.MyRank.Score}."
                };
            }

            result.BattleTopRankList = BattleRankObj.FromInfo(BattleManager.GetBattleRankList(season.Idx, provider));
            result.BattleGradeRankList = BattleRankObj.FromInfo(BattleManager.GetGradeBattleRankList(season.Idx, provider, grade.minScore, grade.maxScore));
            result.BattleFriendRankList = BattleRankObj.FromInfo(BattleManager.GetFriendBattleRankList(season.Idx, provider, request.Token.User_Id));
            result.BattleGuildRankList = BattleRankObj.FromInfo(BattleManager.GetGuildBattleRankList(season.Idx, provider, guildData?.GuildUID ?? 0));

            var allBattleCharacters = BattleManager.GetRecentBattleLogCharacterList(request.Token.User_Id, provider);
            result.BattleDefenseLogList = BattleDefenseLogObj.FromInfo(
                BattleManager.GetUserDefenseLog(request.Token.User_Id, provider),
                allBattleCharacters.Where(x => x.UserID != request.Token.User_Id).ToList(),
                allBattleCharacters.Where(x => x.UserID == request.Token.User_Id).ToList()
            );

            // TODO: do this more efficiently, this is a LOT of SQL calls...
            result.BattleListData = new();
            var opponents = BattleManager.GetBattleList(request.Token.User_Id, season.Idx, provider);
            var index = 0;
            foreach(var opponent in opponents)
            {
                var progress = BattleManager.GetBattleRankUser(opponent.OpponentID, season.Idx, provider);
                var opponentDetail = new BattleData()
                {
                    UserID = (int)opponent.OpponentID,
                    Nickname = progress.Nickname,
                    Rank = progress.Rank,
                    Score = progress.Score,
                    Level = progress.Level,
                    BattleState = opponent.State,
                    GuildName = progress.GuildName,
                    CharCollectionRangeList = new(),
                    BattleCharInfoList = new(),
                    BattleNexusInfo = null
                };

                var collection = CharacterManager.GetCollectionInfo(opponent.OpponentID, provider);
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
                        UserId = opponent.OpponentID
                    });
                }

                var defenseDeck = BattleManager.GetDefenseBattleDeck(opponent.OpponentID, provider);
                if (defenseDeck == null) continue;
                var placements = BattleManager.GetBattlePlacements(opponent.OpponentID, defenseDeck.DeckID, provider);

                var nexus = placements.FirstOrDefault(x => x.CharacterType == EPvPCharacterType.NEXUS);
                if (nexus != null)
                {
                    var nexusDetail = NexusManager.GetNexusInfoByUserID(opponent.OpponentID, provider);
                    var nexusInfo = new CombinedNexusInfo(nexusDetail, NexusManager.GetNexusBuffsByNexusUID(nexusDetail.UID, provider));

                    opponentDetail.BattleNexusInfo = new()
                    {
                        DeckLocation = BattleDeckObj.FromInfo(nexus),
                        Nexus = nexusInfo
                    };
                }

                foreach(var placement in placements.Where(x => x.CharacterType == EPvPCharacterType.CHARACTER))
                {
                    var character = CharacterManager.GetCharacterByID(placement.CharacterID, provider);
                    var costume = EquipmentManager.GetCharacterCostume(placement.CharacterID, provider);
                    var equipment = EquipmentManager.GetEquipmentByCharacterID(placement.CharacterID, provider);
                    foreach(var equip in equipment)
                    {
                        equip.SetSubProperties(EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equip.UID, provider));
                    }

                    opponentDetail.BattleCharInfoList.Add(new()
                    {
                        DeckLocation = BattleDeckObj.FromInfo(placement),
                        Char = CharacterObj.FromCharacterInfo(character),
                        Equipment = equipment,
                        CostumeList = costume != null ? new() { CharacterCostumeObj.FromCostumeInfo(EquipmentManager.GetCostumeByID(costume.CostumeId, provider)) } : new()
                    });
                }

                result.BattleListData[index++] = opponentDetail;
            }

            result.BattleStats = TotalBattleStatsObj.FromInfo(BattleManager.GetBattleStats(request.Token.User_Id, provider));
            result.BattleListCompleteReward = null; // TODO!!
            result.BattleDailyMission = null; // TODO!!

            var previousRank = BattleManager.GetBattleRankUser(request.Token.User_Id, season.Idx - 1, provider);
            var bestSeason = BattleManager.GetBestRankInfo(request.Token.User_Id, provider);
            var bestRank = BattleManager.GetBattleRankUser(request.Token.User_Id, bestSeason?.SeasonID ?? 0, provider);
            result.BattleRankStats = BattleRankStatsObj.FromInfo(previousRank, bestRank, CSPSUtil.GetTimestamp());

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}