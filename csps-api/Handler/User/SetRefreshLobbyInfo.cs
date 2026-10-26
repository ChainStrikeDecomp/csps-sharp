using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetRefreshLobbyInfo : GenericHandler<SetRefreshLobbyInfoRequest, SetRefreshLobbyInfoResponse>
    {
        public override async Task<AbstractResponse<SetRefreshLobbyInfoResponse>> HandleRequest(AbstractRequest<SetRefreshLobbyInfoRequest> request, AbstractDataProvider provider)
        {
            var gameUser = await UserManager.GetGameUserByHiveID(request.Token.Hive_User, provider);
            var userInfo = new CombinedUserInfo(await UserManager.GetHiveUser(request.Token.Hive_User, provider), gameUser);
            var guildInfo = new GuildUserInfo(userInfo, await GuildManager.GetGuildInfoByUserID(gameUser.UserID, provider));

            var guildMemberInfo = await GuildManager.GetGuildMemberInfo(request.Token.User_Id, provider);

            var specialAttendanceData = await UserManager.GetSpecialAttendanceData(request.Token.User_Id, provider);
            // update special attendance data if we've reached the next day, or if there is no attendance data
            if (specialAttendanceData.Count == 0)
            {
                specialAttendanceData.Add(await UserManager.AddSpecialAttendanceData(request.Token.User_Id, CSVManager.SpecialMissions.Find(x => x.id == 1012 && x.day == 1), provider));
            }
            else
            {
                var mostRecentAttendanceData = specialAttendanceData.MaxBy(x => x.AttendanceDay);
                var startTimestamp = CSPSUtil.GetMidnightTimestamp();
                if (mostRecentAttendanceData != null && mostRecentAttendanceData.RewardReceived && mostRecentAttendanceData.AttendanceDay != 7 && mostRecentAttendanceData.UpdateTime < startTimestamp)
                {
                    specialAttendanceData.Add(await UserManager.AddSpecialAttendanceData(request.Token.User_Id, CSVManager.SpecialMissions.Find(x => x.id == 1012 && x.day == mostRecentAttendanceData.AttendanceDay + 1), provider));
                }
            }

            var magicShopData = await UserManager.GetMagicShopData(request.Token.User_Id, provider);
            var boosterData = await UserManager.GetActiveBoosts(request.Token.User_Id, provider);

            var serverEventsList = await ServiceManager.GetHotTimeEvents(provider);
            var worldBossData = await WorldBossManager.GetAttackInfo(provider);

            // update daily attendance data (for mail count)
            var timestamp = DateTime.UtcNow;
            var attendanceData = await UserManager.GetAttendanceDataForMonth(request.Token.User_Id, timestamp.Month, timestamp.Year, provider);
            if (attendanceData.Count == 0)
            {
                attendanceData.Add(new()
                {
                    Day = 0,
                    Month = timestamp.Month,
                    Year = timestamp.Year,
                    StartTime = CSPSUtil.GetYesterdayTimestamp()
                });
            }

            var recentAttendance = attendanceData.MaxBy(x => x.StartTime);
            if (recentAttendance != null && recentAttendance.StartTime < CSPSUtil.GetMidnightTimestamp() && recentAttendance.Day < 28)
            {
                var nextAttendance = await UserManager.AddAttendanceData(request.Token.User_Id, recentAttendance.Day + 1, timestamp.Month, timestamp.Year, provider);

                var rewardData = CSVManager.LoginRewards[nextAttendance.Day];
                var rewardDetail = CSVManager.Rewards.Where(x => x.id == rewardData.reward).ToList();
                var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                var limit = CSPSUtil.GetShortTimestamp() + (rewardData.expire * TimeSpan.SecondsPerDay);
                await UserManager.AddRewardToMailbox(request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_ATTENDANCE, provider, description: rewardData.desc, limit: limit);
            }

            await UserManager.RefreshShopPurchaseLimits(request.Token.User_Id, provider);

            var response = new SetRefreshLobbyInfoResponse()
            {
                MailCount = await UserManager.GetMailCount(request.Token.User_Id, provider),
                FriendRequestReceiveCount = await UserManager.GetReceivedFriendRequestCount(request.Token.User_Id, provider),
                GuildRequestReceiveCount = await GuildManager.GetPendingGuildRequestCount(request.Token.User_Id, provider),
                GuildAttendance = guildMemberInfo.GuildAttendance,
                BlueSword = guildMemberInfo.BlueSword,
                RedSword = guildMemberInfo.RedSword,
                ExpeditionRewardCount = await ExpeditionManager.GetPendingRewardCount(request.Token.User_Id, provider),
                GuildUser = guildInfo,
                SpecialAttendanceList = new(),
                LevelUpPackageList = new(), // TODO: implementation?
                MagicShop = new()
                {
                    OpenSlotCount = magicShopData.SlotCount,
                    NextUpdateTime = magicShopData.UpdateTime
                },
                ShopList = ShopObj.FromInfo(await UserManager.GetShopPurchases(request.Token.User_Id, provider)),
                GmsHotTimeEventList = new(),
                BoosterList = new(),
                EventGoodsType = (await ItemManager.GetGoodsByUserID(request.Token.User_Id, provider)).EventGoodsType,
                WorldBossAttackInfo = worldBossData.EndTime == 0 ? null : new()
                {
                    Season = worldBossData.Id,
                    StartTime = worldBossData.StartTime,
                    EndTime = worldBossData.EndTime,
                    IconTime = worldBossData.IconTime,
                    BossId = worldBossData.BossId,
                    CurrentStep = worldBossData.CurrentStep,
                    NextStepTime = worldBossData.NextStepTime,
                    MaxHp = worldBossData.BossHp,
                    FromDamage = worldBossData.Damage,
                    LastUserId = worldBossData.LastUserId,
                    LastUserNickname = string.Empty,
                    BanInfo = new()
                }
            };

            foreach(var attendance in specialAttendanceData)
            {
                var rewardId = 0;
                if (attendance.StartTime <= CSPSUtil.GetTimestamp()) rewardId = attendance.RewardId;
                if (attendance.RewardReceived) rewardId = 255;

                response.SpecialAttendanceList.Add(new()
                {
                    TypeId = attendance.TypeId,
                    AttendanceDay = attendance.AttendanceDay,
                    AttendanceTime = attendance.StartTime,
                    RewardId = rewardId,
                    UpdateTime = attendance.UpdateTime
                });
            }

            foreach(var timedEvent in serverEventsList)
            {
                response.GmsHotTimeEventList.Add(new()
                {
                    Idx = timedEvent.Id,
                    DungeonChapterType = timedEvent.ChapterType,
                    EventType = timedEvent.EventType,
                    StartTime = timedEvent.StartTime,
                    EndTime = timedEvent.EndTime
                });
            }

            response.BoosterList = await CSPSUtil.GetBoosterList(request.Token.User_Id, provider);

            if (response.WorldBossAttackInfo != null)
            {
                var attackingUser = await UserManager.GetGameUserByUserID(worldBossData.LastUserId, provider);
                response.WorldBossAttackInfo.LastUserNickname = attackingUser.Nickname;
                foreach(var banInfo in await WorldBossManager.GetBanList(worldBossData.Id, provider))
                {
                    response.WorldBossAttackInfo.BanInfo.Add(banInfo.BanId);
                }
            }

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = response
            };
        }
    }
}