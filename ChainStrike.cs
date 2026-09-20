using CSPS.Data.Request;
using CSPS.Handler;
using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Serializers;
using CSPS.Data.Response;
using System.Text;
using Newtonsoft.Json;
using MiniJSON;
using Newtonsoft.Json.Serialization;
using CSPS.Shared;
using CSPS.Manager;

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

        private JsonSerializerSettings serializer = new JsonSerializerSettings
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

        public string MakeRequestLocal(RequestType api, string headersJson, string bodyJson)
        {
            return MakeRequestInternal(api, headersJson, bodyJson);
        }

        public string MakeRequestInternal(RequestType api, string headersJson, string bodyJson)
        {
            string result = "";
            Console.WriteLine($"CSPS backend received packet with API name {api}");
            Console.WriteLine(bodyJson);

            try
            {
                switch (api)
                {
                    case RequestType.CheckPatch:
                        result = HandleRequestInternal(new CheckPatch(), headersJson, bodyJson, authenticated: false);
                        break;
                    case RequestType.Login:
                        result = HandleRequestInternal(new Login(), headersJson, bodyJson, authenticated: false);
                        break;
                    case RequestType.GetGameUrls:
                        // extension for Hive/qpyou forging
                        result = HandleRequestInternal(new GetGameUrls(), headersJson, bodyJson, authenticated: false);
                        break;
                    case RequestType.SetUserNickname:
                        result = HandleRequestInternal(new SetUserNickName(), headersJson, bodyJson);
                        break;
                    case RequestType.GetStageClearList:
                        result = HandleRequestInternal(new GetStageClearList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetChatServerInfo:
                        result = HandleRequestInternal(new GetChatServerInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.GmsNoticeFix:
                        result = HandleRequestInternal(new GmsNoticeFix(), headersJson, bodyJson, authenticated: false);
                        break;
                    case RequestType.CollectionInfo:
                        result = HandleRequestInternal(new CollectionInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.GetBattleDeck:
                        result = HandleRequestInternal(new GetBattleDeck(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCalculateAllBattle:
                        // currently unimplemented, has server-side action only
                        result = HandleRequestInternal(new SetCalculateAllBattle(), headersJson, bodyJson);
                        break;
                    case RequestType.SetTutorialPveTicket:
                        // currently unimplemented, has server-side action only
                        result = HandleRequestInternal(new SetTutorialPveTicket(), headersJson, bodyJson);
                        break;
                    case RequestType.PrequelSkip:
                        // currently unimplemented, has server-side action only
                        result = HandleRequestInternal(new PrequelSkip(), headersJson, bodyJson);
                        break;
                    case RequestType.SetTutorial:
                        result = HandleRequestInternal(new SetTutorial(), headersJson, bodyJson);
                        break;
                    case RequestType.GetGuardianMissionInfo:
                        result = HandleRequestInternal(new GetGuardianMissionInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.SetRefreshLobbyInfo:
                        result = HandleRequestInternal(new SetRefreshLobbyInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.SetRefreshSpecialMissionInfo:
                        result = HandleRequestInternal(new SetRefreshSpecialMissionInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.SetRefreshServerInfo:
                        result = HandleRequestInternal(new SetRefreshServerInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.StartDungeon:
                        result = HandleRequestInternal(new StartDungeon(), headersJson, bodyJson);
                        break;
                    case RequestType.EndDungeon:
                        result = HandleRequestInternal(new EndDungeon(), headersJson, bodyJson);
                        break;
                    case RequestType.GetSpecialAttendanceReward:
                        result = HandleRequestInternal(new GetSpecialAttendanceReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetCharSummon:
                        result = HandleRequestInternal(new GetCharSummon(), headersJson, bodyJson);
                        break;
                    case RequestType.AttendanceReward:
                        result = HandleRequestInternal(new AttendanceReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetMailBoxList:
                        result = HandleRequestInternal(new GetMailBoxList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetMailBoxItemReward:
                        result = HandleRequestInternal(new GetMailBoxItemReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetUserInfo:
                        result = HandleRequestInternal(new GetUserInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendshipPointSend:
                        result = HandleRequestInternal(new FriendshipPointSend(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendList:
                        result = HandleRequestInternal(new FriendList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetGuildUser:
                        result = HandleRequestInternal(new GetGuildUser(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendAddList:
                        result = HandleRequestInternal(new FriendAddList(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendRequestSend:
                        result = HandleRequestInternal(new FriendRequestSend(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendRequestAccept:
                        result = HandleRequestInternal(new FriendRequestAccept(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendDelete:
                        result = HandleRequestInternal(new FriendDelete(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendRepresentativeList:
                        result = HandleRequestInternal(new FriendRepresentativeList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetVisitFriend:
                        result = HandleRequestInternal(new GetVisitFriend(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharTranscendence:
                        result = HandleRequestInternal(new SetCharTranscendence(), headersJson, bodyJson);
                        break;
                    case RequestType.GetDungeonChapterStarReward:
                        result = HandleRequestInternal(new GetDungeonChapterStarReward(), headersJson, bodyJson);
                        break;
                    case RequestType.SellCharacter:
                        result = HandleRequestInternal(new SellCharacter(), headersJson, bodyJson);
                        break;
                    default:
                        result = JsonConvert.SerializeObject(new AbstractResponse<ErrorResponse>()
                        {
                            ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.DATA_PAGE_NOT_EXIST,
                            Result = new()
                            {
                                ErrorMessage = $"Unknown API request type {api}"
                            }
                        }, serializer);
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
                        ErrorMessage = e.ToString()
                    }
                }, serializer);
            }

            return result;
        }

        public string HandleRequestInternal<T1, T2>(GenericHandler<T1, T2> handler, string headers, string body, bool authenticated = true)
            where T1 : GenericRequestParams, new()
            where T2 : GenericResponseParams, new()
        {
            var request = AbstractRequest<T1>.ParseRequestData(headers, body);

            if (authenticated)
            {
                if (string.IsNullOrEmpty(request.Headers.Key))
                {
                    return JsonConvert.SerializeObject(new AbstractResponse<T2>()
                    {
                        ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.SYSTEM_ERROR
                    }, serializer);
                }

                var gameToken = AuthManager.DecodeGameToken(request.Headers.Key);
                if (gameToken == null)
                {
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
                if (response.ErrorCode != (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK)
                {
                    provider.Rollback();
                }
                else
                {
                    provider.Commit();
                }
            }
            catch
            {
                provider.Rollback();
                throw;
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
    }
}
