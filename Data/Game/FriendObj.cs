using CSPS.Data.DBO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class FriendObj
{
    public long UserId { get; set; }
    public string FriendGlobalId { get; set; }
    public string Nickname { get; set; }
    public int Level { get; set; }
    public string HubPicture { get; set; }
    public int Score { get; set; }
    public long LastLoginTime { get; set; }
    public long FpLastSendTime { get; set; }
    public int RepresentativeId { get; set; }
    public int RepresentativeCostumeId { get; set; }
    public string GuildName { get; set; }

    public static FriendObj FromUser(CombinedUserInfo user, GuildInfo? guild)
    {
        return new()
        {
            UserId = user.UserID,
            FriendGlobalId = user.RealTimeBattleUserId,
            Nickname = user.Nickname,
            Level = user.Level,
            HubPicture = user.HubPicture,
            Score = 0,
            LastLoginTime = CSPSUtil.ToShortTimestamp(user.LastLoginTime),
            FpLastSendTime = 0,
            RepresentativeId = user.RepresentativeId,
            RepresentativeCostumeId = user.RepresentativeCostumeId,
            GuildName = guild != null && !string.IsNullOrEmpty(guild.GuildName) ? guild.GuildName : ""
        };
    }
}
