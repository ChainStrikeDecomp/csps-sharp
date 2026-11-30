using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Handler;
using CSPS.Manager;
using CSPS.Shared;
using Newtonsoft.Json;

namespace CSPS
{
    public class ChainStrike
    {
        public static ChainStrike Instance;

        public ChainStrike(AbstractDataProvider provider)
        {
            var _ = new ChainStrikeConfigManager(provider);
            Instance = this;
        }

        public async Task<(int, string)> MakeRequestLocal(RequestType api, string headersJson, string bodyJson)
        {
            return await MakeRequestInternal(api, headersJson, bodyJson);
        }

        public async Task<(int, string)> MakeRequestInternal(RequestType api, string headersJson, string bodyJson)
        {
            string result = "";
            int errorCode = 0;

            Console.WriteLine($"CSPS backend received packet with API name {api}");
            Console.WriteLine(bodyJson);

            try
            {
                switch (api)
                {
                    case RequestType.CheckPatch:
                        (errorCode, result) = await HandleRequestInternal(new CheckPatch(), headersJson, bodyJson, authenticated: false);
                        break;
                    case RequestType.Login:
                        (errorCode, result) = await HandleRequestInternal(new Login(), headersJson, bodyJson, authenticated: false);
                        break;
                    case RequestType.GetGameUrls:
                        // extension for Hive/qpyou forging
                        (errorCode, result) = await HandleRequestInternal(new GetGameUrls(), headersJson, bodyJson, authenticated: false);
                        break;
                    case RequestType.SetUserNickname:
                        (errorCode, result) = await HandleRequestInternal(new SetUserNickName(), headersJson, bodyJson);
                        break;
                    case RequestType.GetStageClearList:
                        (errorCode, result) = await HandleRequestInternal(new GetStageClearList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetChatServerInfo:
                        (errorCode, result) = await HandleRequestInternal(new GetChatServerInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.GmsNoticeFix:
                        (errorCode, result) = await HandleRequestInternal(new GmsNoticeFix(), headersJson, bodyJson, authenticated: false);
                        break;
                    case RequestType.CollectionInfo:
                        (errorCode, result) = await HandleRequestInternal(new CollectionInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.GetBattleDeck:
                        (errorCode, result) = await HandleRequestInternal(new GetBattleDeck(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCalculateAllBattle:
                        // currently unimplemented, has server-side action only
                        (errorCode, result) = await HandleRequestInternal(new SetCalculateAllBattle(), headersJson, bodyJson);
                        break;
                    case RequestType.SetTutorialPveTicket:
                        // currently unimplemented, has server-side action only
                        (errorCode, result) = await HandleRequestInternal(new SetTutorialPveTicket(), headersJson, bodyJson);
                        break;
                    case RequestType.PrequelSkip:
                        // currently unimplemented, has server-side action only
                        (errorCode, result) = await HandleRequestInternal(new PrequelSkip(), headersJson, bodyJson);
                        break;
                    case RequestType.SetTutorial:
                        (errorCode, result) = await HandleRequestInternal(new SetTutorial(), headersJson, bodyJson);
                        break;
                    case RequestType.GetGuardianMissionInfo:
                        (errorCode, result) = await HandleRequestInternal(new GetGuardianMissionInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.SetRefreshLobbyInfo:
                        (errorCode, result) = await HandleRequestInternal(new SetRefreshLobbyInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.SetRefreshSpecialMissionInfo:
                        (errorCode, result) = await HandleRequestInternal(new SetRefreshSpecialMissionInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.SetRefreshServerInfo:
                        (errorCode, result) = await HandleRequestInternal(new SetRefreshServerInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.StartDungeon:
                        (errorCode, result) = await HandleRequestInternal(new StartDungeon(), headersJson, bodyJson);
                        break;
                    case RequestType.EndDungeon:
                        (errorCode, result) = await HandleRequestInternal(new EndDungeon(), headersJson, bodyJson);
                        break;
                    case RequestType.GetSpecialAttendanceReward:
                        (errorCode, result) = await HandleRequestInternal(new GetSpecialAttendanceReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetCharSummon:
                        (errorCode, result) = await HandleRequestInternal(new GetCharSummon(), headersJson, bodyJson);
                        break;
                    case RequestType.AttendanceReward:
                        (errorCode, result) = await HandleRequestInternal(new AttendanceReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetMailBoxList:
                        (errorCode, result) = await HandleRequestInternal(new GetMailBoxList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetMailBoxItemReward:
                        (errorCode, result) = await HandleRequestInternal(new GetMailBoxItemReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetUserInfo:
                        (errorCode, result) = await HandleRequestInternal(new GetUserInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendshipPointSend:
                        (errorCode, result) = await HandleRequestInternal(new FriendshipPointSend(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendList:
                        (errorCode, result) = await HandleRequestInternal(new FriendList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetGuildUser:
                        (errorCode, result) = await HandleRequestInternal(new GetGuildUser(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendAddList:
                        (errorCode, result) = await HandleRequestInternal(new FriendAddList(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendRequestSend:
                        (errorCode, result) = await HandleRequestInternal(new FriendRequestSend(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendRequestAccept:
                        (errorCode, result) = await HandleRequestInternal(new FriendRequestAccept(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendDelete:
                        (errorCode, result) = await HandleRequestInternal(new FriendDelete(), headersJson, bodyJson);
                        break;
                    case RequestType.FriendRepresentativeList:
                        (errorCode, result) = await HandleRequestInternal(new FriendRepresentativeList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetVisitFriend:
                        (errorCode, result) = await HandleRequestInternal(new GetVisitFriend(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharTranscendence:
                        (errorCode, result) = await HandleRequestInternal(new SetCharTranscendence(), headersJson, bodyJson);
                        break;
                    case RequestType.GetDungeonChapterStarReward:
                        (errorCode, result) = await HandleRequestInternal(new GetDungeonChapterStarReward(), headersJson, bodyJson);
                        break;
                    case RequestType.SellCharacter:
                        (errorCode, result) = await HandleRequestInternal(new SellCharacter(), headersJson, bodyJson);
                        break;
                    case RequestType.SetChangeCharRangeStat:
                        (errorCode, result) = await HandleRequestInternal(new SetChangeCharRangeStat(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharLevelUp:
                        (errorCode, result) = await HandleRequestInternal(new SetCharLevelUp(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharDisassemble:
                        (errorCode, result) = await HandleRequestInternal(new SetCharDisassemble(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharLock:
                        (errorCode, result) = await HandleRequestInternal(new SetCharLock(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharRepresentative:
                        (errorCode, result) = await HandleRequestInternal(new SetCharRepresentative(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharEvolution:
                        (errorCode, result) = await HandleRequestInternal(new SetCharEvolution(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharEnchant:
                        (errorCode, result) = await HandleRequestInternal(new SetCharEnchant(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharAwaken:
                        (errorCode, result) = await HandleRequestInternal(new SetCharAwaken(), headersJson, bodyJson);
                        break;
                    case RequestType.SetFloraAwaken:
                        (errorCode, result) = await HandleRequestInternal(new SetFloraAwaken(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharSlotExtend:
                        (errorCode, result) = await HandleRequestInternal(new SetCharSlotExtend(), headersJson, bodyJson);
                        break;
                    case RequestType.SetRelicSlotExtend:
                        (errorCode, result) = await HandleRequestInternal(new SetRelicSlotExtend(), headersJson, bodyJson);
                        break;
                    case RequestType.SetEquipmentSlotExtend:
                        (errorCode, result) = await HandleRequestInternal(new SetEquipmentSlotExtend(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCostumeSlotExtend:
                        (errorCode, result) = await HandleRequestInternal(new SetCostumeSlotExtend(), headersJson, bodyJson);
                        break;
                    case RequestType.CollectionStoryInfo:
                        (errorCode, result) = await HandleRequestInternal(new CollectionStoryInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharEquipmentUninstall:
                        (errorCode, result) = await HandleRequestInternal(new SetCharEquipmentUninstall(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharEquipmentInstall:
                        (errorCode, result) = await HandleRequestInternal(new SetCharEquipmentInstall(), headersJson, bodyJson);
                        break;
                    case RequestType.SetEquipmentReplace:
                        (errorCode, result) = await HandleRequestInternal(new SetEquipmentReplace(), headersJson, bodyJson);
                        break;
                    case RequestType.SellEquipment:
                        (errorCode, result) = await HandleRequestInternal(new SellEquipment(), headersJson, bodyJson);
                        break;
                    case RequestType.SetEquipmentEnchant:
                        (errorCode, result) = await HandleRequestInternal(new SetEquipmentEnchant(), headersJson, bodyJson);
                        break;
                    case RequestType.SetEquipmentAwaken:
                        (errorCode, result) = await HandleRequestInternal(new SetEquipmentAwaken(), headersJson, bodyJson);
                        break;
                    case RequestType.SetEquipmentLock:
                        (errorCode, result) = await HandleRequestInternal(new SetEquipmentLock(), headersJson, bodyJson);
                        break;
                    case RequestType.SetEquipmentRelicEnchant:
                        (errorCode, result) = await HandleRequestInternal(new SetEquipmentRelicEnchant(), headersJson, bodyJson);
                        break;
                    case RequestType.SetEquipmentDisassemble:
                        (errorCode, result) = await HandleRequestInternal(new SetEquipmentDisassemble(), headersJson, bodyJson);
                        break;
                    case RequestType.SetLobbyChar:
                        (errorCode, result) = await HandleRequestInternal(new SetLobbyChar(), headersJson, bodyJson);
                        break;
                    case RequestType.SellCostume:
                        (errorCode, result) = await HandleRequestInternal(new SellCostume(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCostumeInstall:
                        (errorCode, result) = await HandleRequestInternal(new SetCostumeInstall(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCostumeLock:
                        (errorCode, result) = await HandleRequestInternal(new SetCostumeLock(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCostumeReplace:
                        (errorCode, result) = await HandleRequestInternal(new SetCostumeReplace(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCostumeUninstall:
                        (errorCode, result) = await HandleRequestInternal(new SetCostumeUninstall(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCostumeVisible:
                        (errorCode, result) = await HandleRequestInternal(new SetCostumeVisible(), headersJson, bodyJson);
                        break;
                    case RequestType.SetChangeCostumeStatType:
                        (errorCode, result) = await HandleRequestInternal(new SetChangeCostumeStatType(), headersJson, bodyJson);
                        break;
                    case RequestType.ConnectUnity:
                        (errorCode, result) = await HandleRequestInternal(new ConnectUnity(), headersJson, bodyJson);
                        break;
                    case RequestType.GetEquipmentMaking:
                        (errorCode, result) = await HandleRequestInternal(new GetEquipmentMaking(), headersJson, bodyJson);
                        break;
                    case RequestType.GetItemMaking:
                        (errorCode, result) = await HandleRequestInternal(new GetItemMaking(), headersJson, bodyJson);
                        break;
                    case RequestType.CollectionStoryReward:
                        (errorCode, result) = await HandleRequestInternal(new CollectionStoryReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetQuestAchievementReward:
                        (errorCode, result) = await HandleRequestInternal(new GetQuestAchievementReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetDailyQuestReward:
                        (errorCode, result) = await HandleRequestInternal(new GetDailyQuestReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetGuardianMissionReward:
                        (errorCode, result) = await HandleRequestInternal(new GetGuardianMissionReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetSpecialMissionReward:
                        (errorCode, result) = await HandleRequestInternal(new GetSpecialMissionReward(), headersJson, bodyJson);
                        break;
                    case RequestType.StartEventDungeon:
                        (errorCode, result) = await HandleRequestInternal(new StartEventDungeon(), headersJson, bodyJson);
                        break;
                    case RequestType.EndEventDungeon:
                        (errorCode, result) = await HandleRequestInternal(new EndEventDungeon(), headersJson, bodyJson);
                        break;
                    case RequestType.GetCharList:
                        (errorCode, result) = await HandleRequestInternal(new GetCharList(), headersJson, bodyJson);
                        break;
                    case RequestType.GetDayDungeonInfo:
                        (errorCode, result) = await HandleRequestInternal(new GetDayDungeonInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.DayDungeonStart:
                        (errorCode, result) = await HandleRequestInternal(new DayDungeonStart(), headersJson, bodyJson);
                        break;
                    case RequestType.DayDungeonEnd:
                        (errorCode, result) = await HandleRequestInternal(new DayDungeonEnd(), headersJson, bodyJson);
                        break;
                    case RequestType.CronusInfo:
                        (errorCode, result) = await HandleRequestInternal(new CronusInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.CronusClearInfo:
                        (errorCode, result) = await HandleRequestInternal(new CronusClearInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.CronusDungeonStart:
                        (errorCode, result) = await HandleRequestInternal(new CronusDungeonStart(), headersJson, bodyJson);
                        break;
                    case RequestType.CronusDungeonEnd:
                        (errorCode, result) = await HandleRequestInternal(new CronusDungeonEnd(), headersJson, bodyJson);
                        break;
                    case RequestType.CronusRevive:
                        (errorCode, result) = await HandleRequestInternal(new CronusRevive(), headersJson, bodyJson);
                        break;
                    case RequestType.CronusHiddenDungeonStart:
                        (errorCode, result) = await HandleRequestInternal(new CronusHiddenDungeonStart(), headersJson, bodyJson);
                        break;
                    case RequestType.CronusHiddenDungeonEnd:
                        (errorCode, result) = await HandleRequestInternal(new CronusHiddenDungeonEnd(), headersJson, bodyJson);
                        break;
                    case RequestType.ShopInfo:
                        (errorCode, result) = await HandleRequestInternal(new ShopInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.MagicShopInfo:
                        (errorCode, result) = await HandleRequestInternal(new Handler.MagicShopInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.MagicShopSlotExpansion:
                        (errorCode, result) = await HandleRequestInternal(new MagicShopSlotExpansion(), headersJson, bodyJson);
                        break;
                    case RequestType.MagicShopBuy:
                        (errorCode, result) = await HandleRequestInternal(new MagicShopBuy(), headersJson, bodyJson);
                        break;
                    case RequestType.ShopBuy:
                        (errorCode, result) = await HandleRequestInternal(new ShopBuy(), headersJson, bodyJson);
                        break;
                    case RequestType.SetDungeonEnterLimitReset:
                        (errorCode, result) = await HandleRequestInternal(new SetDungeonEnterLimitReset(), headersJson, bodyJson);
                        break;
                    case RequestType.DungeonClearInfo:
                        (errorCode, result) = await HandleRequestInternal(new DungeonClearInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.GetSummonPointReward:
                        (errorCode, result) = await HandleRequestInternal(new GetSummonPointReward(), headersJson, bodyJson);
                        break;
                    case RequestType.DungeonContinue:
                        (errorCode, result) = await HandleRequestInternal(new DungeonContinue(), headersJson, bodyJson);
                        break;
                    case RequestType.GetBattleRankInfo:
                        (errorCode, result) = await HandleRequestInternal(new GetBattleRankInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.GetBattleInfo:
                        (errorCode, result) = await HandleRequestInternal(new GetBattleInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.SetBattleDeck:
                        (errorCode, result) = await HandleRequestInternal(new SetBattleDeck(), headersJson, bodyJson);
                        break;
                    case RequestType.StartRankBattleMatching:
                        (errorCode, result) = await HandleRequestInternal(new StartRankBattleMatching(), headersJson, bodyJson);
                        break;
                    case RequestType.StartBattleRank:
                        (errorCode, result) = await HandleRequestInternal(new StartBattleRank(), headersJson, bodyJson);
                        break;
                    case RequestType.EndBattleRank:
                        (errorCode, result) = await HandleRequestInternal(new EndBattleRank(), headersJson, bodyJson);
                        break;
                    case RequestType.NexusBuffLevelUp:
                        (errorCode, result) = await HandleRequestInternal(new NexusBuffLevelUp(), headersJson, bodyJson);
                        break;
                    case RequestType.NexusStatLevelUp:
                        (errorCode, result) = await HandleRequestInternal(new NexusStatLevelUp(), headersJson, bodyJson);
                        break;
                    case RequestType.NexusEvolution:
                        (errorCode, result) = await HandleRequestInternal(new NexusEvolution(), headersJson, bodyJson);
                        break;
                    case RequestType.GetBattleUserInfo:
                        (errorCode, result) = await HandleRequestInternal(new GetBattleUserInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.GetManagedDeck:
                        (errorCode, result) = await HandleRequestInternal(new GetManagedDeck(), headersJson, bodyJson);
                        break;
                    case RequestType.SetManagedDeck:
                        (errorCode, result) = await HandleRequestInternal(new SetManagedDeck(), headersJson, bodyJson);
                        break;
                    case RequestType.CollectionBoardWrite:
                        (errorCode, result) = await HandleRequestInternal(new CollectionBoardWrite(), headersJson, bodyJson);
                        break;
                    case RequestType.CollectionBoardReadMore:
                        (errorCode, result) = await HandleRequestInternal(new CollectionBoardReadMore(), headersJson, bodyJson);
                        break;
                    case RequestType.CollectionBoardLike:
                        (errorCode, result) = await HandleRequestInternal(new CollectionBoardLike(), headersJson, bodyJson);
                        break;
                    case RequestType.CollectionCharacterWriteGrade:
                        (errorCode, result) = await HandleRequestInternal(new CollectionCharacterWriteGrade(), headersJson, bodyJson);
                        break;
                    case RequestType.CollectionBoardDelete:
                        (errorCode, result) = await HandleRequestInternal(new CollectionBoardDelete(), headersJson, bodyJson);
                        break;
                    case RequestType.GetDungeonSRankReward:
                        (errorCode, result) = await HandleRequestInternal(new GetDungeonSRankReward(), headersJson, bodyJson);
                        break;
                    case RequestType.SetCharUltimateTranscendence:
                        (errorCode, result) = await HandleRequestInternal(new SetCharUltimateTranscendence(), headersJson, bodyJson);
                        break;
                    case RequestType.GetLuckBonus:
                        (errorCode, result) = await HandleRequestInternal(new GetLuckBonus(), headersJson, bodyJson);
                        break;
                    case RequestType.GetEventQuestProgress:
                        (errorCode, result) = await HandleRequestInternal(new GetEventQuestProgress(), headersJson, bodyJson);
                        break;
                    case RequestType.GetEventReward:
                        (errorCode, result) = await HandleRequestInternal(new GetEventReward(), headersJson, bodyJson);
                        break;
                    case RequestType.GetEventSummon:
                        (errorCode, result) = await HandleRequestInternal(new GetEventSummon(), headersJson, bodyJson);
                        break;
                    case RequestType.GetEventSummonClaim:
                        (errorCode, result) = await HandleRequestInternal(new GetEventSummonClaim(), headersJson, bodyJson);
                        break;
                    case RequestType.GetEventSkillUp:
                        (errorCode, result) = await HandleRequestInternal(new GetEventSkillUp(), headersJson, bodyJson);
                        break;
                    case RequestType.GetEventCraftingRoll:
                        (errorCode, result) = await HandleRequestInternal(new GetEventCraftingRoll(), headersJson, bodyJson);
                        break;
                    case RequestType.GetEventCraftingClaim:
                        (errorCode, result) = await HandleRequestInternal(new GetEventCraftingClaim(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossAttackMain:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossAttackMain(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossMain:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossMain(), headersJson, bodyJson);
                        break;
                    case RequestType.StartWorldBoss:
                        (errorCode, result) = await HandleRequestInternal(new StartWorldBoss(), headersJson, bodyJson);
                        break;
                    case RequestType.EndWorldBoss:
                        (errorCode, result) = await HandleRequestInternal(new EndWorldBoss(), headersJson, bodyJson);
                        break;
                    case RequestType.TurnWorldBoss:
                        (errorCode, result) = await HandleRequestInternal(new TurnWorldBoss(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossBossRanking:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossBossRanking(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossCommunityRanking:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossCommunityRanking(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossTotalRanking:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossTotalRanking(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossUserRecord:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossUserRecord(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossClearInfo:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossClearInfo(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossAttackHp:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossAttackHp(), headersJson, bodyJson);
                        break;
                    case RequestType.GetWorldBossAttackRanking:
                        (errorCode, result) = await HandleRequestInternal(new GetWorldBossAttackRanking(), headersJson, bodyJson);
                        break;
                    case RequestType.StartWorldBossAttack:
                        (errorCode, result) = await HandleRequestInternal(new StartWorldBossAttack(), headersJson, bodyJson);
                        break;
                    case RequestType.TurnWorldBossAttack:
                        (errorCode, result) = await HandleRequestInternal(new TurnWorldBossAttack(), headersJson, bodyJson);
                        break;
                    case RequestType.EndWorldBossAttack:
                        (errorCode, result) = await HandleRequestInternal(new EndWorldBossAttack(), headersJson, bodyJson);
                        break;
                    case RequestType.BuyWorldBossAttackGoods:
                        (errorCode, result) = await HandleRequestInternal(new BuyWorldBossAttackGoods(), headersJson, bodyJson);
                        break;
                    case RequestType.BuyEnergyOfDimension:
                        (errorCode, result) = await HandleRequestInternal(new BuyEnergyOfDimension(), headersJson, bodyJson);
                        break;
                    default:
                        result = JsonConvert.SerializeObject(new AbstractResponse<ErrorResponse>()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            Result = new()
                            {
                                CustomMessage = $"Provided endpoint {api} is unimplemented."
                            }
                        }, ChainStrikeConfigManager.Serializer);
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
                }, ChainStrikeConfigManager.Serializer);
                errorCode = ResultConstants.RESULT_ERROR;
            }

            return (errorCode, result);
        }

        public async Task<(int, string)> HandleRequestInternal<T1, T2>(GenericHandler<T1, T2> handler, string headers, string body, bool authenticated = true)
            where T1 : GenericRequestParams, new()
            where T2 : GenericResponseParams, new()
        {
            var request = AbstractRequest<T1>.ParseRequestData(headers, body);

            await using var provider = await ChainStrikeConfigManager.Provider.StartTransaction();
            if (authenticated)
            {
                if (string.IsNullOrEmpty(request.Headers.Key))
                {
                    return ((int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.SYSTEM_ERROR,
                        JsonConvert.SerializeObject(new AbstractResponse<T2>()
                        {
                            ErrorCode = (int) ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.SYSTEM_ERROR
                        }, ChainStrikeConfigManager.Serializer)
                    );
                }

                var gameToken = AuthManager.DecodeGameToken(request.Headers.Key);
                if (gameToken == null)
                {
                    return ((int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.AUTH_V4_ERROR,
                        JsonConvert.SerializeObject(new AbstractResponse<T2>()
                        {
                            ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.AUTH_V4_ERROR
                        }, ChainStrikeConfigManager.Serializer)
                    );
                }

                var userData = await UserManager.GetGameUserByUserID(gameToken.User_Id, provider);
                if (userData.LastLoginTime > gameToken.Start_At)
                {
                    return ((int)ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.MULTI_LOGIN,
                        JsonConvert.SerializeObject(new AbstractResponse<T2>()
                        {
                            ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.MULTI_LOGIN
                        }, ChainStrikeConfigManager.Serializer)
                    );
                }

                request.Token = gameToken;
            }

            AbstractResponse<T2> response;
            try
            {
                response = await handler.HandleRequest(request, provider);
                if (response.ErrorCode != ResultConstants.RESULT_SUCCESS)
                {
                    await provider.Rollback();
                }
                else
                {
                    if (authenticated)
                    {
                        response.QuestAchievementUpdateList = QuestProgressObj.FromQuestInfo(
                            (await QuestManager.GetQuestProgressByUserID(request.Token.User_Id, provider)).Where(x => provider.questDataChanges.Contains(x.ID)).ToList()
                        );
                        response.DailyQuestUpdateList = QuestProgressObj.FromQuestInfo(
                            (await QuestManager.GetAllDailyQuestProgress(request.Token.User_Id, provider)).Where(x => provider.dailyDataChanges.Contains(x.QuestID)).ToList()
                        );
                    }
                    await provider.Commit();
                }
            }
            catch
            {
                await provider.Rollback();
                throw;
            }

            if (response.ErrorCode != ResultConstants.RESULT_SUCCESS)
            {
                return (response.ErrorCode,
                    JsonConvert.SerializeObject(new AbstractResponse<ErrorResponse>()
                    {
                        ErrorCode = response.ErrorCode,
                        Result = new()
                        {
                            CustomMessage = response.ErrorMessage
                        }
                    }, ChainStrikeConfigManager.Serializer)
                );
            }

            long userID = 0;
            if (userID == 0 && request.Token != null)
                userID = request.Token.User_Id;

            if (userID != 0)
            {
                // try to update any goods which are updated by time (e.g. tickets)
                await ItemManager.CheckUpdateGoodsByTimestamp(userID, ChainStrikeConfigManager.Provider);
                response.Goods = await ItemManager.GetGoodsByUserID(userID, ChainStrikeConfigManager.Provider);
            }

            return (response.ErrorCode, JsonConvert.SerializeObject(response, ChainStrikeConfigManager.Serializer));
        }

        public async Task<string> HandleRequestInternal<T>(AbstractResponse<T> response) where T : GenericResponseParams, new()
        {
            // apply user-specific response elements if the user exists
            if (response.UserID != 0)
            {
                response.Goods = await ItemManager.GetGoodsByUserID(response.UserID, ChainStrikeConfigManager.Provider);
            }

            return JsonConvert.SerializeObject(response, ChainStrikeConfigManager.Serializer);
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
            }, ChainStrikeConfigManager.Serializer);
        }

        public static async void BackgroundTasks()
        {
            // this runs once per minute. it's responsible for completing weekly and monthly operations,
            // such as creating new Cronus seasons, or Arena tally.
            while(true)
            {
                await using var transaction = await ChainStrikeConfigManager.Provider.StartTransaction();
                await CronusManager.CreateNewSeason(transaction);
                await BattleManager.CreateNewSeason(transaction);
                await WorldBossManager.UpdateSeason(transaction);
                await WorldBossManager.UpdateAttackSeason(transaction);
                await transaction.Commit();
                await Task.Delay(1000 * 60);
            }
        }
    }
}
