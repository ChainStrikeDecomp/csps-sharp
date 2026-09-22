using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Shared;

public enum RequestType
{
    NoneType,
    CheckPatch,
    GetGameUrls,
    Login,
    SetUserNickname,
    GetStageClearList,
    GetChatServerInfo,
    GmsNoticeFix,
    SetCalculateAllBattle,
    SetTutorialPveTicket,
    PrequelSkip,
    CollectionInfo,
    GetBattleDeck,
    GetHiveAuthServer,
    SetTutorial,
    GetGuardianMissionInfo,
    SetRefreshLobbyInfo,
    SetRefreshSpecialMissionInfo,
    SetRefreshServerInfo,
    StartDungeon,
    EndDungeon,
    GetSpecialAttendanceReward,
    GetCharSummon,
    AttendanceReward,
    GetMailBoxList,
    GetMailBoxItemReward,
    GetUserInfo,
    FriendshipPointSend,
    FriendList,
    GetGuildUser,
    FriendAddList,
    FriendRequestSend,
    FriendRequestAccept,
    FriendDelete,
    FriendRepresentativeList,
    GetVisitFriend,
    SetCharTranscendence,
    GetDungeonChapterStarReward,
    SellCharacter,
    SetChangeCharRangeStat,
    SetCharLevelUp,
    SetCharDisassemble,
    SetCharLock,
    SetCharRepresentative,
    SetCharEvolution,
    SetCharEnchant,
    SetCharAwaken,
    SetFloraAwaken,
    SetCharSlotExtend,
    SetRelicSlotExtend,
    SetEquipmentSlotExtend,
    SetCostumeSlotExtend,
    CollectionStoryInfo
}
