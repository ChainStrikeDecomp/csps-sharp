using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Collections.Generic;
using System.Linq;

namespace CSPS.Handler
{
    public class Login
    {
        public static AbstractResponse<LoginResponse> HandleRequest(AbstractRequest<LoginRequest> request, AbstractDataProvider provider)
        {
            // handle authentication/token-exchange
            // this new game token will be sent back to the client as the new access token.
            var gameToken = AuthManager.DoAuthExchange(request.Data.Params.AccessToken);
            if (AuthManager.GetHiveUserFromToken(request.Data.Params.AccessToken) != request.Data.Params.UserID)
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.AUTH_V4_ERROR
                };
            }

            // create or update Hive and Game users
            UserManager.CreateOrUpdateHiveUser(new(request.Data.Params), provider);
            var isNewUser = UserManager.CreateOrUpdateGameUser(new(request.Data.Params), provider);

            var userInfo = new CombinedUserInfo(UserManager.GetHiveUser(request.Data.Params.UserID, provider), UserManager.GetGameUserByHiveID(request.Data.Params.UserID, provider));
            var guildInfo = new GuildUserInfo(userInfo, GuildManager.GetGuildInfoByUserID(request.Data.Params.UserID, provider));
            var characters = CharacterManager.GetCharacters(request.Data.Params.UserID, provider);
            var dungeonLimits = DungeonManager.GetDungeonLimitsByUserID(request.Data.Params.UserID, provider);
            var nexus = NexusManager.GetNexusInfoByUserID(request.Data.Params.UserID, provider);
            var nexusInfo = new CombinedNexusInfo(nexus, NexusManager.GetNexusBuffsByNexusUID(nexus.UID, provider));
            var objectBuffs = ObjectBuffInfo.FromList(BattleManager.GetObjectBuffsByUserID(request.Data.Params.UserID, provider));
            var itemInventory = ItemManager.GetItemsByUserID(request.Data.Params.UserID, provider);

            var equipmentList = EquipmentManager.GetEquipmentByUserID(request.Data.Params.UserID, provider);
            foreach(var equipment in equipmentList)
            {
                equipment.SetSubProperties(EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipment.UID, provider));
            }

            var characterEquipment = CharacterManager.GetCharacterEquipmentByUserID(request.Data.Params.UserID, provider);
            var tutorials = QuestManager.GetCompletedTutorialsByUserID(request.Data.Params.UserID, provider);
            var quests = QuestManager.GetQuestAchievementsByUserID(request.Data.Params.UserID, provider);
            var summonPoints = UserManager.GetSummonPointsByUserID(request.Data.Params.UserID, provider);
            var chapterRewards = DungeonManager.GetChapterStarRewards(request.Data.Params.UserID, provider);

            var seasonList = BattleManager.GetActiveBattleSeasons(provider);

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    UserInfo = userInfo,
                    GuildUser = guildInfo,
                    CharList = characters,
                    DungeonEnterLimitList = dungeonLimits,
                    Nexus = nexusInfo,
                    ObjectBuffs = objectBuffs,
                    ItemInventoryList = itemInventory,
                    TotalEquipmentList = equipmentList,
                    CharEquipmentList = characterEquipment,
                    TutorialList = tutorials,
                    QuestAchievementList = quests,
                    DungeonChapterStarRewardList = chapterRewards,
                    BattleSeasonList = seasonList,
                    CryptKey = "vmfhwprxmdptmWkd",
                    CryptIV = "zjaxntmgmdgofkUP",
                    CountryCode = userInfo.Country,
                    SummonPoint = summonPoints.SummonPoint,
                    FivestarSelectPoint = summonPoints.FivestarSelectPoint,
                    LegendaryCombinationSelectPoint = summonPoints.LegendaryCombinationSelectPoint,
                    NewUser = isNewUser,
                    SessionKey = gameToken
                }
            };
        }
    }
}