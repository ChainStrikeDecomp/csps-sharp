using CSPS.Data.DBO;
using CSPS.Data.Game;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class SetRefreshLobbyInfoResponse : GenericResponseParams
    {
        public int MailCount { get; set; }
        public int FriendRequestReceiveCount { get; set; }
        public int GuildRequestReceiveCount { get; set; }
        public int GuildAttendance { get; set; }
        public int BlueSword { get; set; }
        public int RedSword { get; set; }
        public int ExpeditionRewardCount { get; set; }
        public GuildUserInfo GuildUser { get; set; }
        public List<SpecialAttendanceObj> SpecialAttendanceList { get; set; }
        public List<LevelUpPackageObj> LevelUpPackageList { get; set; }
        public MagicShopObj MagicShop { get; set; }
        public List<ShopObj> ShopList { get; set; }
        public List<GmsHotTimeEventObj> GmsHotTimeEventList { get; set; }
        public List<UserBoosterObj> BoosterList { get; set; }
        public int EventGoodsType { get; set; }
        public WorldBossAttackSeasonObj WorldBossAttackInfo { get; set; }
    }
}