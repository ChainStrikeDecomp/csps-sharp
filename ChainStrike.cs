using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Handler;
using CSPS.Manager;
using CSPS.Shared;
using GenHTTP.Engine.Shared.Types;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using MiniJSON;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSPS
{
    public class ChainStrike
    {
        // ChainStrike server can be run with 3 authentication modes.
        // LOCAL_KEY means the secret key is shared between the game client and the game server, and FakeHive does not need to run at all. THIS IS INSECURE.
        // PRE_SHARED_KEY means the secret key for FakeHive JWT tokens is shared between both the game server and the auth server.
        // TOKEN_EXCHANGE means the game server needs to forward the auth token to the auth server to verify it and exchange for a game token. This is intended for live service (as it is more secure overall than pre-shared keys).
        public enum AuthExchangeType
        {
            NONE,
            LOCAL_KEY,
            PRE_SHARED_KEY,
            TOKEN_EXCHANGE
        }

        private readonly AbstractDataProvider _provider;

        public AuthExchangeType ExchangeType { get => _exchangeType; }
        private AuthExchangeType _exchangeType = AuthExchangeType.NONE;

        public string AuthSecret { get => authServerKey; }
        private string authServerKey = "";
        private string authServerURL = "";

        public string GameSecret { get => _secretKey; }
        private string _secretKey = Guid.NewGuid().ToString();

        public string ChatSecret { get => _chatKey; }
        private string _chatKey = Guid.NewGuid().ToString();

        public static ChainStrike Instance;

        public bool LuckSystemEnabled { get; private set; } = true;

        public static JsonSerializerSettings serializer = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CustomSnakeCaseStrategy()
            },
            Formatting = Formatting.None,
            NullValueHandling = NullValueHandling.Ignore
        };

        public ChainStrike(AbstractDataProvider provider)
        {
            _provider = provider;
            _provider.Connect();
            _provider.StartUpgrade();

            Upgrader.UpgradeDatabase(_provider);

            Instance = this;

            BackgroundTasks();
        }

        public void SetLocalKey(string key)
        {
            authServerKey = key;
            _exchangeType = AuthExchangeType.LOCAL_KEY;
        }

        public void SetAuthServerKey(string key)
        {
            authServerKey = key;
            _exchangeType = AuthExchangeType.PRE_SHARED_KEY;
        }

        public void SetAuthServerURL(string url)
        {
            authServerURL = url;
            _exchangeType = AuthExchangeType.TOKEN_EXCHANGE;
        }

        public void SetSecretKey(string key)
        {
            _secretKey = key;
        }

        public void SetChatKey(string key)
        {
            _chatKey = key;
        }

        public void SetLuckSystem(bool enabled)
        {
            LuckSystemEnabled = enabled;
        }

        public string MakeRequestLocal(RequestType api, string headersJson, string bodyJson, out int errorCode)
        {
            return MakeRequestInternal(api, headersJson, bodyJson, out errorCode);
        }

        public string MakeRequestInternal(RequestType api, string headersJson, string bodyJson, out int errorCode)
        {
            string result = "";
            Console.WriteLine($"CSPS backend received packet with API name {api}");
            Console.WriteLine(bodyJson);

            try
            {
                switch (api)
                {
                    case RequestType.CheckPatch:
                        result = HandleRequestInternal(new CheckPatch(), headersJson, bodyJson, out errorCode, authenticated: false);
                        break;
                    case RequestType.Login:
                        result = HandleRequestInternal(new Login(), headersJson, bodyJson, out errorCode, authenticated: false);
                        break;
                    case RequestType.GetGameUrls:
                        // extension for Hive/qpyou forging
                        result = HandleRequestInternal(new GetGameUrls(), headersJson, bodyJson, out errorCode, authenticated: false);
                        break;
                    case RequestType.SetUserNickname:
                        result = HandleRequestInternal(new SetUserNickName(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetStageClearList:
                        result = HandleRequestInternal(new GetStageClearList(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetChatServerInfo:
                        result = HandleRequestInternal(new GetChatServerInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GmsNoticeFix:
                        result = HandleRequestInternal(new GmsNoticeFix(), headersJson, bodyJson, out errorCode, authenticated: false);
                        break;
                    case RequestType.CollectionInfo:
                        result = HandleRequestInternal(new CollectionInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetBattleDeck:
                        result = HandleRequestInternal(new GetBattleDeck(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCalculateAllBattle:
                        // currently unimplemented, has server-side action only
                        result = HandleRequestInternal(new SetCalculateAllBattle(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetTutorialPveTicket:
                        // currently unimplemented, has server-side action only
                        result = HandleRequestInternal(new SetTutorialPveTicket(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.PrequelSkip:
                        // currently unimplemented, has server-side action only
                        result = HandleRequestInternal(new PrequelSkip(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetTutorial:
                        result = HandleRequestInternal(new SetTutorial(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetGuardianMissionInfo:
                        result = HandleRequestInternal(new GetGuardianMissionInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetRefreshLobbyInfo:
                        result = HandleRequestInternal(new SetRefreshLobbyInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetRefreshSpecialMissionInfo:
                        result = HandleRequestInternal(new SetRefreshSpecialMissionInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetRefreshServerInfo:
                        result = HandleRequestInternal(new SetRefreshServerInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.StartDungeon:
                        result = HandleRequestInternal(new StartDungeon(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.EndDungeon:
                        result = HandleRequestInternal(new EndDungeon(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetSpecialAttendanceReward:
                        result = HandleRequestInternal(new GetSpecialAttendanceReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetCharSummon:
                        result = HandleRequestInternal(new GetCharSummon(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.AttendanceReward:
                        result = HandleRequestInternal(new AttendanceReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetMailBoxList:
                        result = HandleRequestInternal(new GetMailBoxList(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetMailBoxItemReward:
                        result = HandleRequestInternal(new GetMailBoxItemReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetUserInfo:
                        result = HandleRequestInternal(new GetUserInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.FriendshipPointSend:
                        result = HandleRequestInternal(new FriendshipPointSend(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.FriendList:
                        result = HandleRequestInternal(new FriendList(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetGuildUser:
                        result = HandleRequestInternal(new GetGuildUser(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.FriendAddList:
                        result = HandleRequestInternal(new FriendAddList(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.FriendRequestSend:
                        result = HandleRequestInternal(new FriendRequestSend(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.FriendRequestAccept:
                        result = HandleRequestInternal(new FriendRequestAccept(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.FriendDelete:
                        result = HandleRequestInternal(new FriendDelete(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.FriendRepresentativeList:
                        result = HandleRequestInternal(new FriendRepresentativeList(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetVisitFriend:
                        result = HandleRequestInternal(new GetVisitFriend(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharTranscendence:
                        result = HandleRequestInternal(new SetCharTranscendence(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetDungeonChapterStarReward:
                        result = HandleRequestInternal(new GetDungeonChapterStarReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SellCharacter:
                        result = HandleRequestInternal(new SellCharacter(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetChangeCharRangeStat:
                        result = HandleRequestInternal(new SetChangeCharRangeStat(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharLevelUp:
                        result = HandleRequestInternal(new SetCharLevelUp(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharDisassemble:
                        result = HandleRequestInternal(new SetCharDisassemble(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharLock:
                        result = HandleRequestInternal(new SetCharLock(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharRepresentative:
                        result = HandleRequestInternal(new SetCharRepresentative(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharEvolution:
                        result = HandleRequestInternal(new SetCharEvolution(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharEnchant:
                        result = HandleRequestInternal(new SetCharEnchant(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharAwaken:
                        result = HandleRequestInternal(new SetCharAwaken(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetFloraAwaken:
                        result = HandleRequestInternal(new SetFloraAwaken(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharSlotExtend:
                        result = HandleRequestInternal(new SetCharSlotExtend(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetRelicSlotExtend:
                        result = HandleRequestInternal(new SetRelicSlotExtend(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetEquipmentSlotExtend:
                        result = HandleRequestInternal(new SetEquipmentSlotExtend(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCostumeSlotExtend:
                        result = HandleRequestInternal(new SetCostumeSlotExtend(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CollectionStoryInfo:
                        result = HandleRequestInternal(new CollectionStoryInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharEquipmentUninstall:
                        result = HandleRequestInternal(new SetCharEquipmentUninstall(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCharEquipmentInstall:
                        result = HandleRequestInternal(new SetCharEquipmentInstall(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetEquipmentReplace:
                        result = HandleRequestInternal(new SetEquipmentReplace(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SellEquipment:
                        result = HandleRequestInternal(new SellEquipment(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetEquipmentEnchant:
                        result = HandleRequestInternal(new SetEquipmentEnchant(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetEquipmentAwaken:
                        result = HandleRequestInternal(new SetEquipmentAwaken(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetEquipmentLock:
                        result = HandleRequestInternal(new SetEquipmentLock(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetEquipmentRelicEnchant:
                        result = HandleRequestInternal(new SetEquipmentRelicEnchant(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetEquipmentDisassemble:
                        result = HandleRequestInternal(new SetEquipmentDisassemble(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetLobbyChar:
                        result = HandleRequestInternal(new SetLobbyChar(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SellCostume:
                        result = HandleRequestInternal(new SellCostume(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCostumeInstall:
                        result = HandleRequestInternal(new SetCostumeInstall(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCostumeLock:
                        result = HandleRequestInternal(new SetCostumeLock(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCostumeReplace:
                        result = HandleRequestInternal(new SetCostumeReplace(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCostumeUninstall:
                        result = HandleRequestInternal(new SetCostumeUninstall(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetCostumeVisible:
                        result = HandleRequestInternal(new SetCostumeVisible(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetChangeCostumeStatType:
                        result = HandleRequestInternal(new SetChangeCostumeStatType(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.ConnectUnity:
                        result = HandleRequestInternal(new ConnectUnity(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetEquipmentMaking:
                        result = HandleRequestInternal(new GetEquipmentMaking(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetItemMaking:
                        result = HandleRequestInternal(new GetItemMaking(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CollectionStoryReward:
                        result = HandleRequestInternal(new CollectionStoryReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetQuestAchievementReward:
                        result = HandleRequestInternal(new GetQuestAchievementReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetDailyQuestReward:
                        result = HandleRequestInternal(new GetDailyQuestReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetGuardianMissionReward:
                        result = HandleRequestInternal(new GetGuardianMissionReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetSpecialMissionReward:
                        result = HandleRequestInternal(new GetSpecialMissionReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.StartEventDungeon:
                        result = HandleRequestInternal(new StartEventDungeon(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.EndEventDungeon:
                        result = HandleRequestInternal(new EndEventDungeon(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetCharList:
                        result = HandleRequestInternal(new GetCharList(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetDayDungeonInfo:
                        result = HandleRequestInternal(new GetDayDungeonInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.DayDungeonStart:
                        result = HandleRequestInternal(new DayDungeonStart(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.DayDungeonEnd:
                        result = HandleRequestInternal(new DayDungeonEnd(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CronusInfo:
                        result = HandleRequestInternal(new CronusInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CronusClearInfo:
                        result = HandleRequestInternal(new CronusClearInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CronusDungeonStart:
                        result = HandleRequestInternal(new CronusDungeonStart(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CronusDungeonEnd:
                        result = HandleRequestInternal(new CronusDungeonEnd(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CronusRevive:
                        result = HandleRequestInternal(new CronusRevive(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CronusHiddenDungeonStart:
                        result = HandleRequestInternal(new CronusHiddenDungeonStart(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CronusHiddenDungeonEnd:
                        result = HandleRequestInternal(new CronusHiddenDungeonEnd(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.ShopInfo:
                        result = HandleRequestInternal(new ShopInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.MagicShopInfo:
                        result = HandleRequestInternal(new Handler.MagicShopInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.MagicShopSlotExpansion:
                        result = HandleRequestInternal(new MagicShopSlotExpansion(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.MagicShopBuy:
                        result = HandleRequestInternal(new MagicShopBuy(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.ShopBuy:
                        result = HandleRequestInternal(new ShopBuy(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetDungeonEnterLimitReset:
                        result = HandleRequestInternal(new SetDungeonEnterLimitReset(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.DungeonClearInfo:
                        result = HandleRequestInternal(new DungeonClearInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetSummonPointReward:
                        result = HandleRequestInternal(new GetSummonPointReward(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.DungeonContinue:
                        result = HandleRequestInternal(new DungeonContinue(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetBattleRankInfo:
                        result = HandleRequestInternal(new GetBattleRankInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetBattleInfo:
                        result = HandleRequestInternal(new GetBattleInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetBattleDeck:
                        result = HandleRequestInternal(new SetBattleDeck(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.StartRankBattleMatching:
                        result = HandleRequestInternal(new StartRankBattleMatching(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.StartBattleRank:
                        result = HandleRequestInternal(new StartBattleRank(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.EndBattleRank:
                        result = HandleRequestInternal(new EndBattleRank(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.NexusBuffLevelUp:
                        result = HandleRequestInternal(new NexusBuffLevelUp(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.NexusStatLevelUp:
                        result = HandleRequestInternal(new NexusStatLevelUp(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.NexusEvolution:
                        result = HandleRequestInternal(new NexusEvolution(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetBattleUserInfo:
                        result = HandleRequestInternal(new GetBattleUserInfo(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetManagedDeck:
                        result = HandleRequestInternal(new GetManagedDeck(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.SetManagedDeck:
                        result = HandleRequestInternal(new SetManagedDeck(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CollectionBoardWrite:
                        result = HandleRequestInternal(new CollectionBoardWrite(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CollectionBoardReadMore:
                        result = HandleRequestInternal(new CollectionBoardReadMore(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CollectionBoardLike:
                        result = HandleRequestInternal(new CollectionBoardLike(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CollectionCharacterWriteGrade:
                        result = HandleRequestInternal(new CollectionCharacterWriteGrade(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.CollectionBoardDelete:
                        result = HandleRequestInternal(new CollectionBoardDelete(), headersJson, bodyJson, out errorCode);
                        break;
                    case RequestType.GetDungeonSRankReward:
                        result = HandleRequestInternal(new GetDungeonSRankReward(), headersJson, bodyJson, out errorCode);
                        break;
                    default:
                        result = JsonConvert.SerializeObject(new AbstractResponse<ErrorResponse>()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            Result = new()
                            {
                                CustomMessage = $"Provided endpoint {api} is unimplemented."
                            }
                        }, serializer);
                        errorCode = ResultConstants.RESULT_ERROR;
                        break;
                }
            } catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                result = JsonConvert.SerializeObject(new AbstractResponse<ErrorResponse>()
                {
                    ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.SYSTEM_ERROR,
                    Result = new()
                    {
                        CustomMessage = e.ToString().Split("\n")[0]
                    }
                }, serializer);
                errorCode = ResultConstants.RESULT_ERROR;
            }

            return result;
        }

        public string HandleRequestInternal<T1, T2>(GenericHandler<T1, T2> handler, string headers, string body, out int errorCode, bool authenticated = true)
            where T1 : GenericRequestParams, new()
            where T2 : GenericResponseParams, new()
        {
            var request = AbstractRequest<T1>.ParseRequestData(headers, body);

            if (authenticated)
            {
                if (string.IsNullOrEmpty(request.Headers.Key))
                {
                    errorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.SYSTEM_ERROR;
                    return JsonConvert.SerializeObject(new AbstractResponse<T2>()
                    {
                        ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.SYSTEM_ERROR
                    }, serializer);
                }

                var gameToken = AuthManager.DecodeGameToken(request.Headers.Key);
                if (gameToken == null)
                {
                    errorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.AUTH_V4_ERROR;
                    return JsonConvert.SerializeObject(new AbstractResponse<T2>()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.AUTH_V4_ERROR
                    }, serializer);
                }

                request.Token = gameToken;
            }

            var provider = _provider.StartTransaction();
            AbstractResponse<T2> response;
            try
            {
                response = handler.HandleRequest(request, provider);
                if (response.ErrorCode != ResultConstants.RESULT_SUCCESS)
                {
                    provider.Rollback();
                }
                else
                {
                    if (authenticated)
                    {
                        response.QuestAchievementUpdateList = QuestProgressObj.FromQuestInfo(
                            QuestManager.GetQuestProgressByUserID(request.Token.User_Id, provider).Where(x => provider.questDataChanges.Contains(x.ID)).ToList()
                        );
                        response.DailyQuestUpdateList = QuestProgressObj.FromQuestInfo(
                            QuestManager.GetAllDailyQuestProgress(request.Token.User_Id, provider).Where(x => provider.dailyDataChanges.Contains(x.QuestID)).ToList()
                        );
                    }
                    provider.Commit();
                }
            }
            catch
            {
                provider.Rollback();
                throw;
            }

            errorCode = response.ErrorCode;
            if (response.ErrorCode != ResultConstants.RESULT_SUCCESS)
            {
                return JsonConvert.SerializeObject(new AbstractResponse<ErrorResponse>()
                {
                    ErrorCode = response.ErrorCode,
                    Result = new()
                    {
                        CustomMessage = response.ErrorMessage
                    }
                }, serializer);
            }

            long userID = 0;
            if (userID == 0 && request.Token != null)
                userID = request.Token.User_Id;

            if (userID != 0)
            {
                // try to update any goods which are updated by time (e.g. tickets)
                ItemManager.CheckUpdateGoodsByTimestamp(userID, _provider);
                response.Goods = ItemManager.GetGoodsByUserID(userID, _provider);
            }

            return JsonConvert.SerializeObject(response, serializer);
        }

        public string HandleRequestInternal<T>(AbstractResponse<T> response) where T : GenericResponseParams, new()
        {
            // apply user-specific response elements if the user exists
            if (response.UserID != 0)
            {
                response.Goods = ItemManager.GetGoodsByUserID(response.UserID, _provider);
            }

            return JsonConvert.SerializeObject(response, serializer);
        }

        public void Shutdown()
        {
            _provider.Shutdown();
        }

        public string GetEndpointError(string endpoint)
        {
            return JsonConvert.SerializeObject(new AbstractResponse<ErrorResponse>()
            {
                ErrorCode = ResultConstants.RESULT_ERROR,
                Result = new()
                {
                    CustomMessage = $"Requested endpoint {endpoint} is not implemented."
                }
            }, serializer);
        }

        private async void BackgroundTasks()
        {
            // this runs once per minute. it's responsible for completing weekly and monthly operations,
            // such as creating new Cronus seasons, or Arena tally.
            while(true)
            {
                CronusManager.CreateNewSeason(this._provider);
                BattleManager.CreateNewSeason(this._provider);
                await Task.Delay(1000 * 60);
            }
        }
    }
}
