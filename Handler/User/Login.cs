using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Collections.Generic;
using System.Linq;

namespace CSPS.Handler
{
    public class Login : GenericHandler<LoginRequest, LoginResponse>
    {
        public override AbstractResponse<LoginResponse> HandleRequest(AbstractRequest<LoginRequest> request, AbstractDataProvider provider)
        {
            // handle authentication/token-exchange
            // this new game token will be sent back to the client as the new access token.
            if (AuthManager.DecodeHiveToken(request.Data.Params.AccessToken).User_Id != request.Data.Params.UserID)
            {
                return new()
                {
                    ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.AUTH_V4_ERROR
                };
            }

            // create or update Hive and Game users
            UserManager.CreateOrUpdateHiveUser(new(request.Data.Params), provider);
            var isNewUser = UserManager.CreateOrUpdateGameUser(new(request.Data.Params), provider);

            var gameUser = UserManager.GetGameUserByHiveID(request.Data.Params.UserID, provider);
            var gameToken = AuthManager.DoAuthExchange(request.Data.Params.AccessToken, gameUser);

            if (string.IsNullOrEmpty(gameUser.Nickname)) isNewUser = true;

            var userInfo = new CombinedUserInfo(UserManager.GetHiveUser(request.Data.Params.UserID, provider), gameUser);
            var guildInfo = new GuildUserInfo(userInfo, GuildManager.GetGuildInfoByUserID(gameUser.UserID, provider));
            var characters = CharacterManager.GetCharacters(gameUser.UserID, provider);
            var dungeonLimits = DungeonManager.GetDungeonLimitsByUserID(gameUser.UserID, provider);
            var nexus = NexusManager.GetNexusInfoByUserID(gameUser.UserID, provider);
            var nexusInfo = new CombinedNexusInfo(nexus, NexusManager.GetNexusBuffsByNexusUID(nexus.UID, provider));
            var objectBuffs = ObjectBuffInfo.FromList(BattleManager.GetObjectBuffsByUserID(gameUser.UserID, provider));
            var itemInventory = ItemManager.GetItemsByUserID(gameUser.UserID, provider);

            var equipmentList = EquipmentManager.GetEquipmentByUserID(gameUser.UserID, provider);
            foreach(var equipment in equipmentList)
            {
                equipment.SetSubProperties(EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipment.UID, provider));
            }

            var characterEquipment = CharacterManager.GetCharacterEquipmentByUserID(gameUser.UserID, provider);
            var tutorials = QuestManager.GetCompletedTutorialsByUserID(gameUser.UserID, provider);
            var quests = QuestManager.GetQuestAchievementsByUserID(gameUser.UserID, provider);
            var summonPoints = UserManager.GetSummonPointsByUserID(gameUser.UserID, provider);
            var chapterRewards = DungeonManager.GetChapterStarRewards(gameUser.UserID, provider);

            var seasonList = BattleManager.GetActiveBattleSeasons(provider);

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                UserID = gameUser.UserID,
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