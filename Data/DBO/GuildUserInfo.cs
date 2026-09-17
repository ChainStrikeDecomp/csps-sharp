namespace CSPS.Data.DBO
{
    public class GuildUserInfo
    {
        // from CombinedUserInfo
        public long UserID { get; set; }
        public long LastLoginTime { get; set; }
        public string Nickname { get; set; }
        public int Level { get; set; }
        public string HubPicture { get; set; }
        public string RealTimeBattleUserID { get; set; }
        public int RepresentativeID { get; set; }
        public int RepresentativeCostumeID { get; set; }

        // from GuildInfo
        public int GuildGrade { get; set; }
        public int BattleScore { get; set; }
        public int GuildUID { get; set; }
        public int GuildWithdrawReservation { get; set; }
        public int GuildWithdrawTime { get; set; }

        // generated/defaults
        public bool IsBattleDeck { get; set; }
        public bool State { get; set; }

        public GuildUserInfo(CombinedUserInfo user, GuildInfo guild)
        {
            UserID = user.UserID;
            LastLoginTime = user.LastLoginTime;
            Nickname = user.Nickname;
            Level = user.Level;
            HubPicture = user.HubPicture;
            RealTimeBattleUserID = user.RealTimeBattleUserId;
            RepresentativeID = user.RepresentativeId;
            RepresentativeCostumeID = user.RepresentativeCostumeId;

            GuildGrade = guild.GuildGrade;
            BattleScore = guild.BattleScore;
            GuildUID = guild.GuildUID;
            GuildWithdrawReservation = guild.GuildWithdrawReservation;
            GuildWithdrawTime = guild.GuildWithdrawTime;

            IsBattleDeck = true;
            State = guild.GuildUID != 0;
        }
    }

    public class GuildInfo
    {
        public int GuildUID { get; set; }
        public string GuildName { get; set; }
        public int GuildGrade { get; set; }
        public int BattleScore { get; set; }
        public int GuildWithdrawReservation { get; set; }
        public int GuildWithdrawTime { get; set; }
        public int GuildOwner { get; set; }
        public string Introduction { get; set; }
        public string Notice { get; set; }
        public int Mark1 { get; set; }
        public int Mark2 { get; set; }
        public int Mark3 { get; set; }
        public int Mark4 { get; set; }
        public int MaxMember { get; set; }
        public int GBAutoAttend { get; set; }
        public int JoinType { get; set; }
    }
}